# Mini-Shazam

An audio fingerprinting and acoustic recognition engine implemented from scratch in C# (.NET 10).

The goal of this project is to implement the core acoustic identification algorithms behind Shazam—including hardware PCM ingestion, discrete signal processing, spectral peak extraction, combinatorial hashing, and inverted-index time-offset alignment—without relying on third-party DSP or FFT black boxes.

---

## Architecture Pipeline

```text
[1. Audio Ingestion] ────► [2. DSP / FFT] ────► [3. Peak Extraction] ────► [4. Hash Indexing] ────► [5. Matching Engine]
   - 16-bit PCM               - Hann Window        - Log-scale Bins           - Anchor/Target Pairs     - Scatter Plot Offsets
   - FIFO Accumulator         - Radix-2 FFT        - Local Maxima Filter      - 32-bit Hash Keys        - Histogram Alignment
   - 75% Overlap Frames       - Magnitude Spectrum - Constellation Map        - Inverted Index Table    - Confidence Scoring
  (COMPLETED)                (UPCOMING)           (UPCOMING)                 (UPCOMING)                (UPCOMING)
```

---

## Current Status: Phase 1 Completed

### Implemented Mechanics

- **Real-Time Hardware Ingestion:** Integrated `NAudio.Wave.WaveIn` to capture raw audio at CD quality ($44,100\text{ Hz}$, 16-bit mono).
- **Bitwise PCM Unpacking:** Direct little-endian byte reconstruction into signed 16-bit integers using bitwise shift operations: `(short)(b1 << 8 | b0)`.
- **Amplitude Normalization:** Full-scale linear mapping from 16-bit dynamic range `[-32768, 32767]` to normalized 32-bit single-precision floats `[-1.0f, 1.0f]`.
- **Sliding Window Accumulator:** Thread-safe FIFO sample accumulation with fixed-size frame extraction:
  - **Window Size ($N$):** $4096 \text{ samples} \approx 92.88\text{ ms}$
  - **Hop Size ($H$):** $1024 \text{ samples} \approx 23.22\text{ ms}$
  - **Temporal Overlap:** $75\%$ overlap between consecutive analytical windows.
- **Event-Driven Dispatch:** Sliced analytical frames are dispatched through multicast delegates (`Action<float[]>`) to decoupled consumers without blocking hardware audio buffers.

---

## Roadmap

- [x] **Phase 1: Audio Capture & Ingestion**
  - [x] 16-bit PCM hardware capture via NAudio
  - [x] Bitwise unpacking and floating-point normalization
  - [x] Overlapping sliding-window buffer accumulator
- [ ] **Phase 2: Signal Processing & Frequency Domain**
  - [ ] Precomputed Hann windowing to suppress spectral leakage
  - [ ] In-place Radix-2 Cooley-Tukey Fast Fourier Transform (FFT)
  - [ ] Complex-to-magnitude spectrum conversion
- [ ] **Phase 3: Peak Extraction & Constellation Mapping**
  - [ ] Logarithmic frequency band subdivision (Bark / Mel-style grouping)
  - [ ] Local peak filtering to construct 2D time-frequency constellation maps
- [ ] **Phase 4: Combinatorial Hashing & Database**
  - [ ] Anchor-point pairing within a localized target zone
  - [ ] Bit-packed 32-bit integer keys: `[Frequency 1 | Frequency 2 | Delta-Time]`
  - [ ] Inverted index database schema for song signatures
- [ ] **Phase 5: Time-Offset Matching & Visualizer**
  - [ ] Temporal scatter plot generation ($\delta t = t_{\text{track}} - t_{\text{sample}}$)
  - [ ] Histogram binning for peak-offset verification
  - [ ] Simple WinForms diagnostic UI

---

## Tech Stack & Requirements

- **Runtime:** .NET 10 SDK
- **OS Platform:** Windows (utilizes Windows Multimedia API via NAudio)
- **Audio Library:** NAudio 3.0.0 (used strictly for hardware I/O)
- **Language Features:** C# 12 / 13 (Pattern matching, nullable references, modern memory spans)

---

## Getting Started

### Clone and Run

```powershell
# Clone the repository
git clone https://github.com/<your-username>/mini-shazam.git
cd mini-shazam

# Restore dependencies
dotnet restore

# Run in Release mode
dotnet run -c Release
```

---

## License

This project is licensed under the [MIT License](LICENSE).
