import cv2, numpy as np, os

img_path = "extracted_textures/image_0.jpg"
bgr = cv2.imread(img_path, cv2.IMREAD_COLOR)
hsv = cv2.cvtColor(bgr, cv2.COLOR_BGR2HSV)

h, s, v = cv2.split(hsv)

# Daha dar ve güvenli mavi maskesi
blue_mask = ((h >= 90) & (h <= 140) & (s >= 80) & (v >= 40))

# --- Hue kaydırma ---
h2 = h.copy()
delta_h = 72   # kırmızıya yaklaşma miktarı
h2[blue_mask] = (h2[blue_mask].astype(np.int16) + delta_h) % 180

# --- Saturation artırma ---
s2 = s.copy()
sat_gain = 1.3   # 1.2 – 1.6 arası güzel olur
s2[blue_mask] = np.clip(
    s2[blue_mask].astype(np.float32) * sat_gain,
    0, 255
).astype(np.uint8)

# (İstersen hafif parlaklık da eklenebilir)
v2 = v.copy()
v2[blue_mask] = np.clip(v2[blue_mask] * 1.05, 100, 255).astype(np.uint8)

hsv2 = cv2.merge([h2, s2, v2])
out_bgr = cv2.cvtColor(hsv2, cv2.COLOR_HSV2BGR)

out_path = "extracted_textures/image_0_hueshift.jpg"
cv2.imwrite(out_path, out_bgr)

print("Wrote:", out_path)
