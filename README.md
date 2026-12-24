<p align="left">
  <a href="README.md"><img src="https://img.shields.io/badge/Bahasa%20Indonesia-Aktif-9e2228?style=for-the-badge" alt="Bahasa Indonesia"></a>
  <a href="README.en.md"><img src="https://img.shields.io/badge/English-Baca-2b2b33?style=for-the-badge" alt="English"></a>
</p>

# FATAL FRAME II: Crimson Butterfly REMAKE — Mod Bahasa Indonesia

Mod terjemahan **Bahasa Indonesia** lengkap untuk game **FATAL FRAME II: Crimson Butterfly REMAKE** (PC / Steam — kompatibel dengan versi terbaru **v1.04** / `data_svn 18127`).

> **Catatan:** Terjemahan pada mod ini dibuat dengan bantuan **AI (LLM)** menggunakan panduan glosarium istilah khusus (*glossary*) dan validasi otomatis untuk seluruh tag, kode kontrol, serta placeholder game. Sebagian kalimat atau nuansa dialog mungkin belum sepenuhnya diuji di setiap adegan — masukan, koreksi, maupun Pull Request dari komunitas sangat terbuka!

## Fitur & Cakupan Terjemahan
- **5.954 entri teks** (100% teks aktif di dalam game) diterjemahkan ke Bahasa Indonesia:
  - **Cerita & Dialog**: Subtitle event/cutscene (`EVENT`), bab (`CHAPTER`), profil karakter (`CHARACTER`), seluruh dokumen/catatan/buku kuno (`FILE`), judul film (`MOVIE_TITLE`), teka-teki (`PUZZLE`), dan petunjuk (`HINT`).
  - **Antarmuka & Gameplay**: Menu (`MENU`), barang & jimat (`ITEM`), sistem & catatan sutradara (`SYSTEM`), peta (`MAP`), kamus istilah (`DICTIONARY`), HUD/tombol (`CAPTION`), notifikasi (`NOTICE`), tutorial (`TUTORIAL`), catatan bermain (`PLAY_RECORD`), trofi/achievement (`TROPHY`), dan pesan sistem PC (`PC`).
- **Validasi otomatis (0 error)**: Seluruh tag warna, ikon tombol kontrol, placeholder (`{}`, `%ls`, `[[ID]]`), dan pemisah kotak dialog (`#`) terjaga utuh.

## Cara Pemasangan

### Opsi 1: Installer `.exe` Otomatis (Rekomendasi)
1. Unduh `FF2R-BahasaIndonesia-Installer-vX.X.X.exe` dari halaman [**Releases**](https://github.com/kagefortysix/fatal-frame-2-remake-indonesia/releases/latest).
2. Jalankan file `.exe` — folder game akan terdeteksi otomatis (default Steam: `C:\Program Files (x86)\Steam\steamapps\common\FatalFrameII`, atau pilih lewat tombol **Browse**).
3. Klik **Pasang Mod**. Installer akan mem-backup file asli secara otomatis (`.bak_orig`) sebelum memasang mod.
4. Untuk mengembalikan game ke Bahasa Inggris asli kapan saja, buka lagi installer dan klik **Uninstall**.

### Opsi 2: Copy-Paste Manual (via ZIP)
1. Unduh `FF2R-BahasaIndonesia-Manual-vX.X.X.zip` dari halaman **Releases**.
2. **Backup dulu** dua file asli di folder instalasi game kamu:
   - `archive\archive_06.lnk`
   - `archive\load_inf_06.bin`
3. Ekstrak folder `archive` dari ZIP ke folder utama game (timpa/replace saat diminta).
4. Jalankan game dan pastikan bahasa teks diatur ke **English** (mod ini menggantikan slot bahasa Inggris).

### Opsi 3: Build & Pasang via Skrip Python (Untuk Kontributor / Edit Teks)
1. Pastikan Python 3.10+ terpasang.
2. Jalankan perintah berikut (ganti path sesuai lokasi instalasi game kamu):
   ```powershell
   python ff2r_tool.py --game-dir "LOKASI_FOLDER_GAME" extract
   python ff2r_tool.py --game-dir "LOKASI_FOLDER_GAME" validate
   python ff2r_tool.py --game-dir "LOKASI_FOLDER_GAME" build
   python ff2r_tool.py --game-dir "LOKASI_FOLDER_GAME" install
   ```
3. Untuk mengembalikan ke Bahasa Inggris asli:
   ```powershell
   python ff2r_tool.py --game-dir "LOKASI_FOLDER_GAME" uninstall
   ```

## Kontribusi & Perbaikan Terjemahan
- Seluruh teks terjemahan tersimpan dalam format JSON yang mudah diedit di [`translations/v104_id.json`](translations/v104_id.json) dengan acuan istilah di [`glossary.md`](glossary.md).
- Untuk perbaikan cepat, kamu juga bisa menambahkan entri override di `translations/fixes.json` dengan format `{"KATEGORI:INDEX": "Teks baru"}`.
- Setelah mengedit, jalankan `python ff2r_tool.py validate` untuk memastikan tidak ada tag atau placeholder yang rusak sebelum membuat Pull Request atau build ulang.

## Catatan VirusTotal (False Positive)
Installer `.exe` ini dibuat dengan **Inno Setup 6** dan bersifat **100% open-source** (source code tersedia di [`installer/ff2r_id_setup.iss`](installer/ff2r_id_setup.iss)). Karena file `.exe` belum ditandatangani sertifikat *Code Signing* berbayar serta membungkus file arsip terkompresi `archive_06.lnk`, beberapa engine antivirus berbasis AI minor dapat menampilkan *false positive* di VirusTotal, sementara **Microsoft Defender** dan antivirus utama lainnya menyatakan file ini aman. Jika ragu, kamu bisa menggunakan paket **Manual ZIP (`FF2R-BahasaIndonesia-Manual-vX.X.X.zip`)** yang tidak mengandung file `.exe` sama sekali.

## Disclaimer
Proyek ini adalah mod terjemahan buatan penggemar (*fan translation*) non-komersial dan tidak berafiliasi dengan KOEI TECMO GAMES. Seluruh hak cipta game dan aset asli dimiliki oleh pemilik resminya.
