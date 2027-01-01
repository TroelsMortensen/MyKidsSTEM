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

/** One note on each instrument: frequency, start, length and volume (1 is normal). */
const players = {
    piano: (f, t, s, v) => { note(f, t, s * 1.5, 'triangle', 0.26 * v); note(f * 2, t, s * 0.8, 'sine', 0.07 * v); note(f * 3, t, s * 0.4, 'sine', 0.03 * v); },
    xylophone: (f, t, s, v) => { note(f * 2, t, s * 0.7, 'sine', 0.26 * v); note(f * 8, t, 0.08, 'sine', 0.06 * v); },
    bells: (f, t, s, v) => [1, 2.76, 5.4].forEach((partial, i) => note(f * 2 * partial, t, s * (2.2 - i * 0.6), 'sine', 0.17 * v / (i + 1))),
    guitar: (f, t, s, v) => voice(f / 2, t, s * 1.8, { attack: 0.004, decay: true, cutoff: 2600, volume: 0.24 * v }),
    flute: (f, t, s, v) => voice(f, t, s * 1.1, { type: 'triangle', attack: 0.07, cutoff: 1800, vibrato: 4, volume: 0.24 * v }),
    trumpet: (f, t, s, v) => voice(f, t, s, { attack: 0.04, cutoff: 2400, volume: 0.15 * v }),
    violin: (f, t, s, v) => voice(f, t, s * 1.2, { attack: 0.14, cutoff: 3200, vibrato: 6, volume: 0.11 * v })
};

export function playNote(name, frequency, milliseconds, volume) {
    if (!muted) players[name]?.(frequency, 0, milliseconds / 1000, volume);
}

/** Filtered noise that swells and fades: wind, rain, steam. */
function hiss(startIn, seconds, { type = 'bandpass', from = 1000, to = from, volume = 0.3, attack = 0.05, q = 1 }) {
    const ctx = getContext();
    if (!ctx) return;
    const start = ctx.currentTime + startIn;
    const buffer = ctx.createBuffer(1, Math.ceil(ctx.sampleRate * seconds), ctx.sampleRate);
    const samples = buffer.getChannelData(0);
    for (let i = 0; i < samples.length; i++) samples[i] = Math.random() * 2 - 1;
    const source = ctx.createBufferSource();
    const filter = ctx.createBiquadFilter();
    const gain = ctx.createGain();
    source.buffer = buffer;
    filter.type = type;
    filter.Q.value = q;
    filter.frequency.setValueAtTime(from, start);
    filter.frequency.exponentialRampToValueAtTime(to, start + seconds);
    gain.gain.setValueAtTime(0.0001, start);
    gain.gain.exponentialRampToValueAtTime(volume, start + attack);
    gain.gain.exponentialRampToValueAtTime(0.0001, start + seconds);
    source.connect(filter).connect(gain).connect(ctx.destination);
    source.start(start);
}

const times = (count, gap, play) => { for (let i = 0; i < count; i++) play(i * gap, i); };

const effects = {
    siren: () => times(6, 0.38, (t, i) => voice(i % 2 ? 440 : 587, t, 0.38, { type: 'square', attack: 0.02, cutoff: 1500, volume: 0.13 })),
    train: () => {
        [466, 587, 698].forEach(f => voice(f, 0, 0.8, { type: 'triangle', attack: 0.08, cutoff: 2200, volume: 0.1 }));
        times(6, 0.26, t => hiss(0.95 + t, 0.2, { from: 900, to: 400, volume: 0.35, attack: 0.02 }));
    },
    horn: () => times(2, 0.42, t => [392, 494].forEach(f => voice(f, t, 0.3, { attack: 0.02, cutoff: 1800, volume: 0.14 }))),
    bicycle: () => times(2, 0.45, t => times(4, 0.06, d => note(2100, t + d, 0.35, 'sine', 0.12))),
    helicopter: () => times(16, 0.11, t => hiss(t, 0.1, { type: 'lowpass', from: 500, to: 120, volume: 0.6, attack: 0.01 })),
    rain: () => { hiss(0, 2.4, { type: 'highpass', from: 2500, volume: 0.1, attack: 0.5 }); times(14, 0.15, t => note(1400 + Math.random() * 1400, t + Math.random() * 0.1, 0.05, 'sine', 0.05)); },
    wind: () => { hiss(0, 1.4, { from: 300, to: 900, volume: 0.5, attack: 0.8, q: 3 }); hiss(1, 1.5, { from: 800, to: 250, volume: 0.5, attack: 0.5, q: 3 }); },
    thunder: () => { hiss(0, 0.5, { type: 'lowpass', from: 1800, to: 200, volume: 0.8, attack: 0.01 }); hiss(0.25, 2.2, { type: 'lowpass', from: 260, to: 70, volume: 1, attack: 0.1 }); },
    waves: () => times(2, 1.3, t => hiss(t, 1.6, { type: 'lowpass', from: 400, to: 1500, volume: 0.3, attack: 0.8 })),
    clock: () => times(6, 0.42, (t, i) => note(i % 2 ? 1300 : 1900, t, 0.05, 'square', 0.1)),
    phone: () => times(2, 0.8, t => times(10, 0.05, (d, i) => note(i % 2 ? 1100 : 880, t + d, 0.06, 'square', 0.07))),
    doorbell: () => [[659, 0], [523, 0.5]].forEach(([f, t]) => players.bells(f / 2, t, 0.8, 1.3)),
    drip: () => times(4, 0.5, t => note(500, t, 0.09, 'sine', 0.3, 1300)),
    keys: () => times(12, 0.09, t => note(3000 + Math.random() * 3000, t, 0.12, 'triangle', 0.07)),
    zip: () => times(22, 0.03, (t, i) => hiss(t, 0.03, { from: 1200 + i * 130, volume: 0.5, attack: 0.004, q: 4 })),
    bird: () => times(3, 0.42, t => { note(2600, t, 0.12, 'sine', 0.14, 3800); note(3600, t + 0.14, 0.14, 'sine', 0.14, 2500); }),
    bee: () => voice(190, 0, 1.7, { attack: 0.3, cutoff: 1500, vibrato: 14, volume: 0.13 }),
    frog: () => times(2, 0.5, t => times(7, 0.035, d => note(170, t + d, 0.04, 'square', 0.15, 230))),
    owl: () => [[0, 0.3], [0.5, 0.18], [0.72, 0.7]].forEach(([t, s]) => voice(370, t, s, { type: 'sine', attack: 0.07, cutoff: 900, vibrato: 5, volume: 0.3 })),
    cow: () => { voice(147, 0, 1.5, { attack: 0.25, cutoff: 620, vibrato: 2, volume: 0.34 }); voice(151, 0.1, 1.3, { attack: 0.2, cutoff: 480, volume: 0.2 }); }
};

export function effect(name) {
    if (!muted) effects[name]?.();
}

/* ---- The orchestra: sixteen half beats over four chords, planned a little ahead so the players keep time ---- */
const HALF_BEAT = 0.23;
const chords = [[262, 330, 392], [349, 440, 523], [392, 494, 587], [262, 330, 392]];
const melody = [659, 0, 784, 659, 880, 0, 784, 698, 784, 0, 587, 784, 659, 587, 523, 0];
const parts = {
    drum: (step, at) => { if (step % 4 === 0) drumHit(at); else if (step % 4 === 2) hiss(at, 0.12, { type: 'highpass', from: 1500, volume: 0.25, attack: 0.005 }); },
    shaker: (step, at) => hiss(at, 0.06, { type: 'highpass', from: 5000, volume: step % 2 ? 0.16 : 0.08, attack: 0.01 }),
    bass: (step, at, chord) => { if (step % 2 === 0) voice((step % 4 ? chord[2] : chord[0]) / 2, at, 0.4, { type: 'triangle', attack: 0.01, decay: true, cutoff: 900, volume: 0.4 }); },
    guitar: (step, at, chord) => { if (step % 2 === 1) chord.forEach((f, i) => voice(f, at + i * 0.015, 0.4, { attack: 0.004, decay: true, cutoff: 2200, volume: 0.09 })); },
    bells: (step, at, chord) => players.bells(chord[[0, 1, 2, 1][step % 4]], at, 0.25, 0.45),
    flute: (step, at) => { if (melody[step]) players.flute(melody[step], at, 0.3, 0.6); }
};

let band = [];
let bandTimer = 0;

export function setOrchestra(names) {
    band = names;
    if (band.length === 0) {
        clearInterval(bandTimer);
        bandTimer = 0;
        return;
    }
    const ctx = getContext();
    if (!ctx || bandTimer) return;

    let step = 0;
    let next = ctx.currentTime + 0.1;
    bandTimer = setInterval(() => {
        // After a pause, such as a hidden tab, go on from now instead of catching up.
        if (next < ctx.currentTime) next = ctx.currentTime + 0.05;
        while (next < ctx.currentTime + 0.25) {
            if (!muted) for (const name of band) parts[name]?.(step, next - ctx.currentTime, chords[step >> 2]);
            step = (step + 1) % 16;
            next += HALF_BEAT;
        }
    }, 60);
}

export function tone(frequency, milliseconds) {
    if (muted) return;
    const seconds = milliseconds / 1000;
    note(frequency, 0, seconds, 'triangle', 0.26);
    note(frequency * 4, 0, seconds * 0.4, 'sine', 0.05);
}
