# 🌑 Umbra

**Umbra** is a lightweight Windows tool designed to **protect OLED displays** from image retention and long-term burn-in.  
It works by displaying a subtle, animated **dark-noise overlay** across all connected monitors — ensuring gentle pixel activity even during static screen usage.

---

## ✨ Features

- 🖥️ **Per-monitor overlay** — covers each screen independently and evenly.  
- 🌌 **Two display modes:**  
  - **Blackout:** pure black, full-screen dimming.  
  - **Noise drift:** ultra-low luminance random noise with slow motion.  
- ⚡ **Top-most rendering** — stays above all windows and system elements.  
- 🔒 **Cursor auto-hide** for complete visual coverage.  
- 💡 **OLED-safe brightness** — operates at minimal light output (RGB 5–12).  
- 🔄 **Dynamic toggle** — can be switched on and off instantly.  

---

## 🧠 How It Works

Unlike a static black image, **Umbra’s noise drift** continuously activates pixels with randomized micro-variations in brightness and position.  
This gentle movement equalizes pixel wear, prevents differential aging, and mitigates retention effects caused by bright, unchanging content such as documents or development tools.

By running Umbra periodically — for example during short breaks — the OLED panel remains uniformly exercised, maintaining consistent brightness and color balance over time.

---

## 🧩 Why It Matters

OLED panels naturally age at different rates depending on which pixels are used most.  
Static, high-contrast interfaces (like white backgrounds or toolbars) can accelerate uneven wear.  
Umbra restores balance by simulating **uniform dynamic usage** with minimal energy and no visible distraction.

---

## ⚙️ Requirements

- Windows 10 or 11  
- .NET 8.0 or later  
- WPF support  
- Multi-monitor environments supported  

---

## 🖤 Philosophy

> **Umbra** doesn’t dim your display — it preserves it.  
> A quiet layer of movement beneath the surface, keeping every pixel alive and balanced.

---

## 📜 License

MIT License © 2025
