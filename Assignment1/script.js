// Apex Tiger: Vanilla canvas engine with sub-frame crossfade & ambient embers
const TOTAL_FRAMES = 10;
const canvas = document.getElementById('animation-canvas');
const ctx = canvas.getContext('2d');
const frameDisplay = document.getElementById('frame-display');
const progressFill = document.getElementById('progress-fill');
const playBtn = document.getElementById('btn-play');
const toggleUiBtn = document.getElementById('btn-toggle-ui');
const scrollContainer = document.querySelector('.scroll-container');

const images = [];
let loadedCount = 0;
let currentFrame = 0;
let targetFrame = 0;
let isPlaying = false;
let playDirection = 1;

// Ambient floating ember particles
const sparks = Array.from({ length: 35 }, () => ({
  x: Math.random(),
  y: Math.random(),
  size: Math.random() * 2.2 + 0.8,
  speedY: Math.random() * 0.0018 + 0.0006,
  speedX: (Math.random() - 0.5) * 0.0006,
  alpha: Math.random() * 0.7 + 0.3
}));

// Preload 10 frames with cache-buster to instantly pick up new tiger images
const timestamp = Date.now();
for (let i = 1; i <= TOTAL_FRAMES; i++) {
  const img = new Image();
  const num = String(i).padStart(3, '0');
  img.src = `Frames/frame_${num}.jpg?v=${timestamp}`;
  img.onload = () => {
    loadedCount++;
    if (loadedCount === 1) render(0);
  };
  images.push(img);
}

// Render full 16:9 frame with crossfade & ambient glow
function render(frameVal) {
  const dpr = window.devicePixelRatio || 1;
  const cw = canvas.clientWidth;
  const ch = canvas.clientHeight;

  if (canvas.width !== cw * dpr || canvas.height !== ch * dpr) {
    canvas.width = cw * dpr;
    canvas.height = ch * dpr;
  }

  ctx.save();
  ctx.scale(dpr, dpr);

  // Pure dark void background
  ctx.fillStyle = '#030508';
  ctx.fillRect(0, 0, cw, ch);

  // Cross-fade frame indices & sub-frame fraction
  const clamped = Math.min(TOTAL_FRAMES - 1, Math.max(0, frameVal));
  const idxA = Math.floor(clamped);
  const idxB = Math.min(TOTAL_FRAMES - 1, idxA + 1);
  const t = clamped - idxA;

  const imgA = images[idxA];
  const imgB = images[idxB];

  if (imgA && imgA.complete && imgA.naturalWidth > 0) {
    const imgRatio = imgA.naturalWidth / imgA.naturalHeight; // 736/414 = 1.777 (16:9)
    const canvasRatio = cw / ch;

    let dw, dh;
    if (canvasRatio > imgRatio) {
      dh = ch * 0.96;
      dw = dh * imgRatio;
    } else {
      dw = cw * 0.96;
      dh = dw / imgRatio;
    }

    const dx = (cw - dw) / 2;
    const dy = (ch - dh) / 2;

    // Ambient fiery radial glow behind tiger
    const glow = ctx.createRadialGradient(cw / 2, ch / 2, 40, cw / 2, ch / 2, dw * 0.55);
    glow.addColorStop(0, 'rgba(255, 87, 34, 0.16)');
    glow.addColorStop(0.6, 'rgba(255, 60, 0, 0.05)');
    glow.addColorStop(1, 'rgba(0, 0, 0, 0)');
    ctx.fillStyle = glow;
    ctx.fillRect(0, 0, cw, ch);

    // Primary frame A
    ctx.drawImage(imgA, dx, dy, dw, dh);

    // Smooth alpha blend with frame B (smooths 10 discrete steps into continuous motion)
    if (t > 0 && imgB && imgB.complete && imgB.naturalWidth > 0) {
      ctx.globalAlpha = t;
      ctx.drawImage(imgB, dx, dy, dw, dh);
      ctx.globalAlpha = 1.0;
    }
  }

  // Draw floating fiery embers rising from water
  ctx.fillStyle = '#ff7a00';
  for (const s of sparks) {
    ctx.globalAlpha = s.alpha * 0.85;
    ctx.beginPath();
    ctx.arc(s.x * cw, s.y * ch, s.size, 0, Math.PI * 2);
    ctx.fill();

    s.y -= s.speedY;
    s.x += s.speedX;
    if (s.y < 0) {
      s.y = 1;
      s.x = Math.random();
    }
  }

  ctx.restore();
}

// Map scroll position to frame
function onScroll() {
  if (isPlaying) return;
  const maxScroll = document.documentElement.scrollHeight - window.innerHeight;
  const progress = maxScroll > 0 ? Math.min(1, Math.max(0, window.scrollY / maxScroll)) : 0;
  targetFrame = progress * (TOTAL_FRAMES - 1);
  if (progressFill) progressFill.style.width = `${(progress * 100).toFixed(1)}%`;
}

// 60FPS Render Loop with inertial easing
function loop() {
  if (isPlaying) {
    targetFrame += 0.04 * playDirection;
    if (targetFrame >= TOTAL_FRAMES - 1) {
      targetFrame = TOTAL_FRAMES - 1;
      playDirection = -1;
    } else if (targetFrame <= 0) {
      targetFrame = 0;
      playDirection = 1;
    }
    const maxScroll = document.documentElement.scrollHeight - window.innerHeight;
    if (maxScroll > 0) {
      window.scrollTo({
        top: (targetFrame / (TOTAL_FRAMES - 1)) * maxScroll,
        behavior: 'auto'
      });
    }
  }

  // Smooth lerp (0.09 easing for fluid stride)
  currentFrame += (targetFrame - currentFrame) * 0.09;

  render(currentFrame);

  if (frameDisplay) {
    const displayIndex = Math.min(TOTAL_FRAMES, Math.floor(currentFrame) + 1);
    frameDisplay.textContent = `${String(displayIndex).padStart(2, '0')} / ${String(TOTAL_FRAMES).padStart(2, '0')}`;
  }

  requestAnimationFrame(loop);
}

// Interactive controls
playBtn?.addEventListener('click', () => {
  isPlaying = !isPlaying;
  playBtn.textContent = isPlaying ? '⏸ Pause Stride' : '▶ Auto Stride';
});

toggleUiBtn?.addEventListener('click', () => {
  if (!scrollContainer) return;
  const isHidden = scrollContainer.classList.toggle('focus-mode');
  toggleUiBtn.textContent = isHidden ? '👁 Show Story' : '👁 Focus View';
});

window.addEventListener('scroll', onScroll, { passive: true });
window.addEventListener('resize', () => render(currentFrame));

// Self-check per Ponytail
console.assert(TOTAL_FRAMES === 10, 'Assertion Failed: TOTAL_FRAMES must be 10');
console.assert(!!ctx, 'Assertion Failed: Canvas 2D context not found');

requestAnimationFrame(loop);
