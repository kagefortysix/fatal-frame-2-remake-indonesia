# FATAL FRAME II: Crimson Butterfly REMAKE — Glosarium & Panduan Terjemahan Bahasa Indonesia

## 1. Gaya Bahasa & Nada
- **Bahasa Indonesia alami, atmosferik, dan sesuai genre horor psikologis Jepang.**
- **Dialog karakter (`EVENT`, `HINT`, `PUZZLE`)**: Gunakan bahasa tutur Indonesia yang natural dan emosional (aku/kamu atau menyebut nama langsung: Mio, Mayu, dll.). Mio adalah adik kembar Mayu — ia memanggil kakaknya "Mayu" (seperti versi Inggris) atau sesuai konteks emosional. Untuk karakter dewasa/arwah kuno/pendeta, gunakan bahasa yang lebih formal/khidmat/mencekam ("aku/kau" atau "saya/Anda" sesuai konteks).
- **Dokumen, catatan, buku kuno, bab, dan lore (`FILE`, `CHAPTER`, `CHARACTER`, `SYSTEM` lore)**: Gunakan bahasa baku, sastra, dan bernuansa misterius/mencekam.
- **UI, Menu, Tutorial, Item, Notifikasi (`MENU`, `TUTORIAL`, `ITEM`, `NOTICE`, `CAPTION`, `PLAY_RECORD`, `TROPHY`, `PC`, `MAP`)**: Ringkas, jelas, mudah dibaca di layar game (hindari kalimat terlalu panjang agar tidak meluber dari kotak UI!).

## 2. Aturan Wajib Preservasi Tag & Kode Kontrol (SANGAT PENTING!)
JANGAN PERNAH mengubah, menghapus, menerjemahkan isi, atau mengubah jumlah token berikut:
1. **Tag warna / tombol / ikon**: `^00~COLOR,TUTORIAL~`, `^00~COLOR,WHITE~`, `^00~FUNCTEX,MOVE~`, `^00~TEXTURE,...~`, dan semua pola `^...~...~`. Letakkan tag `^00~COLOR,...~` membungkus kata yang setara dalam Bahasa Indonesia, dan pertahankan tag penutup `^00~COLOR,WHITE~` tepat seperti aslinya!
2. **Placeholder format**: `{}`, `{0}`, `{1}`, `{2}`, `{:02}`, `{:0>2}`, `{:2}`, `%s`, `%ls`, `%d`, `%ld`, `%%`. Pertahankan bentuk dan jumlahnya 100% sama!
3. **Referensi ID**: `[[123456]]` — pertahankan persis apa adanya!
4. **Pemisah halaman kotak dialog**: `#` — WAJIB mempertahankan JUMLAH karakter `#` yang PERSIS SAMA dengan teks Inggris, diletakkan di batas kalimat/halaman yang alami!
5. **Karakter khusus / PUA**: `\ue002` (spasi khusus non-breaking di layar kredit/promo), `\ue003` (simbol kata terhapus/buram dalam dokumen kuno), `※`, `∞`, `×`, `…`, `—` — pertahankan persis apa adanya!
6. **Baris baru (`\r\n`)**: Pertahankan struktur paragraf dan baris baru secara alami.

## 3. Glosarium Resmi (Wajib Konsisten di Semua Kategori)
### Judul & Nama Karakter (JANGAN diterjemahkan)
- `FATAL FRAME II: Crimson Butterfly REMAKE` -> `FATAL FRAME II: Crimson Butterfly REMAKE`
- `Camera Obscura` -> `Camera Obscura`
- `Mio Amakura`, `Mayu Amakura`, `Misao`, `Shizu` -> tetap
- `Sae Kurosawa`, `Yae Kurosawa`, `Ryokan Kurosawa` -> tetap
- `Itsuki Tachibana`, `Mutsuki Tachibana`, `Chitose Tachibana` -> tetap
- `Akane Kiryu`, `Azami Kiryu`, `Yoshitatsu Kiryu` -> tetap
- `Miyako Sudo`, `Masumi Makimura`, `Ryozo Munakata`, `Seijiro Makabe` / `Seijirou Makabe`, `Dr. Kunihiko Aso` / `Dr. Aso` -> tetap
- `Kusabi` -> `Kusabi`

### Lokasi & Nama Tempat
- `Minakami Village` -> `Desa Minakami`
- `All God's Village` -> `Desa Semua Dewa`
- `The Lost Village` -> `Desa yang Hilang`
- `Osaka House` -> `Rumah Osaka`
- `Kurosawa House` -> `Rumah Kurosawa`
- `Kiryu House` -> `Rumah Kiryu`
- `Tachibana House` -> `Rumah Tachibana`
- `Tsuchihara House` -> `Rumah Tsuchihara`
- `Kureha Shrine` -> `Kuil Kureha`
- `Whisper Bridge` -> `Jembatan Bisikan`
- `Misono Hill` -> `Bukit Misono`
- `1st Floor` -> `Lantai 1`, `2nd Floor` -> `Lantai 2`, `Underground` -> `Bawah Tanah`

### Lore, Ritual & Judul Bab
- `Crimson Butterfly` -> `Kupu-Kupu Merah`
- `Crimson Sacrifice Ritual` -> `Ritual Pengorbanan Merah`
- `The Repentance` -> `Penyesalan`
- `The Hidden Ceremony` -> `Upacara Tersembunyi`
- `The Abyss` / `Hellish Abyss` -> `Jurang Neraka` (atau `Jurang` bila singkat)
- `Chapter One: The Lost Village` -> `Bab Satu: Desa yang Hilang`
- `Chapter Two: The Twin Maidens` -> `Bab Dua: Gadis Kembar`
- `Chapter Three: The Repentance` -> `Bab Tiga: Penyesalan`
- `Chapter Four: The Hidden Ceremony` -> `Bab Empat: Upacara Tersembunyi`
- `Chapter Five: The Sacrifice` -> `Bab Lima: Pengorbanan`
- `Chapter Six: The Remaining` -> `Bab Enam: Yang Tersisa`
- `Chapter Seven: Sae` -> `Bab Tujuh: Sae`
- `Chapter Eight: The Waning Moon` -> `Bab Delapan: Bulan Menurun`
- `Final Chapter: Crimson Butterfly` -> `Bab Terakhir: Kupu-Kupu Merah`
- `Chapter Zero: The Abyss` -> `Bab Nol: Jurang Neraka`
- `Side Story` -> `Kisah Sampingan`

### Entitas Roh & Mekanika Game
- `Wraith` / `Wraiths` -> `Arwah Jahat` (atau `Arwah` jika ringkas)
- `Specter` / `Specters` -> `Penampakan`
- `Revenant` / `Revenants` -> `Roh Pendendam`
- `Spirit` / `Spirits` -> `Roh`
- `Willpower` -> `Daya Batin`
- `Health` / `HP` -> `Kesehatan` / `HP`
- `Fatal Frame` -> `Fatal Frame` (pertahankan!)
- `Fatal Time` -> `Fatal Time` (pertahankan!)
- `Shutter Chance` -> `Shutter Chance` (pertahankan!)
- `Zero Shot` -> `Zero Shot` (pertahankan!)
- `Special Shot` -> `Bidikan Khusus`
- `Stealth Shot` -> `Bidikan Senyap`
- `Filter` -> `Filter` (`Standard` -> `Standar`, `Paraceptual` -> `Paraseptual`, `Exposure` -> `Eksposur`, `Radiant` -> `Radian`)
- `Grab Attack` -> `Serangan Cengkeraman`
- `Leer Attack` -> `Serangan Tatapan`
- `Vanishing Traces` -> `Jejak yang Menghilang`
- `Phantom Exposé` -> `Pengungkapan Arwah`
- `Unbinding of Blood` -> `Pembebasan Darah`
- `Aggravated` (wraith state) -> `Murka`

### Item & Perlengkapan
- `Type-07 Film` -> `Film Tipe-07` (sama untuk Tipe-14, Tipe-61, Tipe-90, Tipe-00)
- `Herbal Medicine` -> `Obat Herbal`
- `Sacred Water` -> `Air Suci`
- `Moon Incense` / `Lunar Incense` -> `Dupa Bulan`
- `Stone Mirror` -> `Cermin Batu`
- `Flashlight` -> `Senter`
- `Spirit Radio` -> `Radio Roh`
- `Spirit Stone` / `Spirit Stone Shard` -> `Batu Roh` / `Pecahan Batu Roh`
- `Spirit Orb` -> `Bola Roh`
- `Film Reel` -> `Gulungan Film`
- `Family Crest` -> `Lambang Keluarga`
- `Twin Dolls` / `Hina Doll` -> `Boneka Kembar` / `Boneka Hina`
- `Files` (menu) -> `Dokumen`
- `Items` (menu) -> `Barang` (atau `Item`)
- `Map` -> `Peta`
- `Charm` / `Charms` -> `Jimat`
