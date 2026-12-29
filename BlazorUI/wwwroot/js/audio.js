// Danish speech through the browser's own voices, plus small synthesised sound effects.

let context = null;
let muted = false;
let danishVoice = null;
let voicesSettled = false;
let currentUtterance = null; // kept referenced: Chrome can garbage-collect a speaking utterance
let blockedText = null;
let finishCurrent = null;

function refreshVoices() {
    const voices = window.speechSynthesis?.getVoices() ?? [];
    const danish = voices.filter(v => /^da([-_]|$)/i.test(v.lang));
    danishVoice = danish.find(v => /natural/i.test(v.name)) ?? danish[0] ?? null;
    if (voices.length > 0) voicesSettled = true;
}

export function init(isMuted) {
    muted = isMuted;
    refreshVoices();
    window.speechSynthesis?.addEventListener?.('voiceschanged', refreshVoices);
    // Some devices never report any voice; stop waiting after a while.
    setTimeout(() => { voicesSettled = true; }, 3000);

    // Browsers block sound until the first touch. Say the held-back line then.
    window.addEventListener('pointerup', () => {
        getContext();
        if (blockedText) {
            const text = blockedText;
            blockedText = null;
            speak(text);
        }
    });
}

export function setMuted(isMuted) {
    muted = isMuted;
    if (muted) stopSpeech();
}

export function hasDanishVoice() {
    return danishVoice !== null || !voicesSettled;
}

export function stopSpeech() {
    blockedText = null;
    window.speechSynthesis?.cancel();
    finishCurrent?.();
}

/** Speaks the text and resolves when it is done, interrupted or impossible. */
export function speak(text) {
    stopSpeech();
    if (muted || !text || !window.speechSynthesis) return Promise.resolve();
    if (navigator.userActivation && !navigator.userActivation.hasBeenActive) {
        blockedText = text;
        return Promise.resolve();
    }

    return new Promise(resolve => {
        const utterance = new SpeechSynthesisUtterance(text);
        utterance.lang = 'da-DK';
        if (danishVoice) utterance.voice = danishVoice;
        utterance.rate = 0.9;
        utterance.pitch = 1.15;

        let safety = 0;
        const done = () => {
            clearTimeout(safety);
            if (finishCurrent === done) finishCurrent = null;
            resolve();
        };
        safety = setTimeout(done, 2500 + text.length * 120);
        finishCurrent = done;
        utterance.onend = done;
        utterance.onerror = done;
        currentUtterance = utterance;

        // Chrome on Android drops a line spoken in the same tick as cancel().
        setTimeout(() => {
            if (finishCurrent === done) window.speechSynthesis.speak(currentUtterance);
        }, 60);
    });
}

function getContext() {
    const AudioContextType = window.AudioContext ?? window.webkitAudioContext;
    if (!AudioContextType) return null;
    context ??= new AudioContextType();
    if (context.state === 'suspended') context.resume();
    return context;
}

function note(frequency, startIn, seconds, type = 'sine', volume = 0.18, slideTo = null) {
    const ctx = getContext();
    if (!ctx) return;
    const start = ctx.currentTime + startIn;
    const oscillator = ctx.createOscillator();
    const gain = ctx.createGain();
    oscillator.type = type;
    oscillator.frequency.setValueAtTime(frequency, start);
    if (slideTo) oscillator.frequency.exponentialRampToValueAtTime(slideTo, start + seconds);
    gain.gain.setValueAtTime(0.0001, start);
    gain.gain.exponentialRampToValueAtTime(volume, start + 0.015);
    gain.gain.exponentialRampToValueAtTime(0.0001, start + seconds);
    oscillator.connect(gain).connect(ctx.destination);
    oscillator.start(start);
    oscillator.stop(start + seconds + 0.02);
}

const sounds = {
    pop: () => note(520, 0, 0.12, 'sine', 0.2, 880),
    drop: () => note(420, 0, 0.14, 'triangle', 0.22, 260),
    wrong: () => { note(300, 0, 0.18, 'sine', 0.16, 240); note(240, 0.16, 0.22, 'sine', 0.14, 200); },
    correct: () => [523, 659, 784, 1047].forEach((f, i) => note(f, i * 0.08, 0.25, 'triangle', 0.18)),
    win: () => [523, 523, 659, 784, 659, 784, 1047].forEach((f, i) => note(f, i * 0.12, 0.32, 'triangle', 0.2)),
    munch: () => [0, 0.1, 0.2].forEach(t => note(190, t, 0.08, 'square', 0.07, 110)),
    splash: () => [900, 640, 460, 330].forEach((f, i) => note(f, i * 0.05, 0.16, 'sine', 0.13, f * 0.6)),
    step: () => note(660, 0, 0.09, 'square', 0.05)
};

/** A held note with its own envelope; used to imitate instruments. */
function voice(frequency, startIn, seconds, { type = 'sawtooth', attack = 0.02, decay = false, cutoff = 2000, vibrato = 0, volume = 0.16 }) {
    const ctx = getContext();
    if (!ctx) return;
    const start = ctx.currentTime + startIn;
    const end = start + seconds;
    const oscillator = ctx.createOscillator();
    const filter = ctx.createBiquadFilter();
    const gain = ctx.createGain();
    oscillator.type = type;
    oscillator.frequency.value = frequency;
    filter.type = 'lowpass';
    filter.frequency.setValueAtTime(cutoff, start);
    if (decay) filter.frequency.exponentialRampToValueAtTime(300, end);
    gain.gain.setValueAtTime(0.0001, start);
    gain.gain.exponentialRampToValueAtTime(volume, start + attack);
    if (!decay) gain.gain.setValueAtTime(volume, Math.max(start + attack, end - 0.12));
    gain.gain.exponentialRampToValueAtTime(0.0001, end);
    if (vibrato) {
        const wobble = ctx.createOscillator();
        const depth = ctx.createGain();
        wobble.frequency.value = 5.5;
        depth.gain.value = vibrato;
        wobble.connect(depth).connect(oscillator.frequency);
        wobble.start(start);
        wobble.stop(end);
    }
    oscillator.connect(filter).connect(gain).connect(ctx.destination);
    oscillator.start(start);
    oscillator.stop(end + 0.02);
}

function noise(startIn, seconds, volume) {
    const ctx = getContext();
    if (!ctx) return;
    const buffer = ctx.createBuffer(1, Math.ceil(ctx.sampleRate * seconds), ctx.sampleRate);
    const samples = buffer.getChannelData(0);
    for (let i = 0; i < samples.length; i++) samples[i] = (Math.random() * 2 - 1) * (1 - i / samples.length) ** 3;
    const source = ctx.createBufferSource();
    const gain = ctx.createGain();
    source.buffer = buffer;
    gain.gain.value = volume;
    source.connect(gain).connect(ctx.destination);
    source.start(ctx.currentTime + startIn);
}

function drumHit(startIn) {
    note(170, startIn, 0.28, 'sine', 0.5, 55);
    noise(startIn, 0.12, 0.22);
}

const instruments = {
    drum: () => [0, 0.35, 0.55, 0.75].forEach(drumHit),
    bell: () => [0, 0.7].forEach(t => [1, 2.76, 5.4].forEach((partial, i) => note(740 * partial, t, 1.4 - i * 0.35, 'sine', 0.2 / (i + 1)))),
    trumpet: () => [[392, 0, 0.16], [392, 0.2, 0.16], [392, 0.4, 0.16], [523, 0.6, 0.7]]
        .forEach(([f, t, s]) => voice(f, t, s, { attack: 0.04, cutoff: 2400, volume: 0.17 })),
    guitar: () => [147, 220, 294, 370, 440].forEach((f, i) => voice(f, i * 0.13, 1.3, { attack: 0.004, decay: true, cutoff: 2600, volume: 0.2 })),
    violin: () => [[587, 0, 0.7], [740, 0.7, 1.1]].forEach(([f, t, s]) => voice(f, t, s, { attack: 0.18, cutoff: 3200, vibrato: 7, volume: 0.11 }))
};

export function instrument(name) {
    if (!muted) instruments[name]?.();
}

export function drum() {
    if (!muted) drumHit(0);
}

export function play(name) {
    if (!muted) sounds[name]?.();
}

export function tone(frequency, milliseconds) {
    if (muted) return;
    const seconds = milliseconds / 1000;
    note(frequency, 0, seconds, 'triangle', 0.26);
    note(frequency * 4, 0, seconds * 0.4, 'sine', 0.05);
}
