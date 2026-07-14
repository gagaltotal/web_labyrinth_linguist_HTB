# Labyrinth Linguist Web

Repository ini berisi challenge web CTF bertema server-side template injection yang dijalankan menggunakan Spring Boot dan Apache Velocity. Aplikasi menerima input pengguna melalui parameter text dan menampilkannya kembali ke halaman web. Challenge ini sengaja dibuat rentan untuk melatih eksploitasi template injection dan pembacaan file lokal.

## Deskripsi Singkat

Aplikasi ini menyediakan form sederhana untuk memasukkan teks. Saat halaman diakses, server membaca template HTML, mengganti placeholder, lalu merender hasilnya. Karena penggunaan template engine yang tidak aman, input pengguna dapat dieksploitasi untuk menjalankan eksekusi template yang merugikan.

## Tujuan Challenge

Tujuan dari challenge ini adalah:

- Memahami celah server-side template injection (SSTI)
- Mengeksploitasi render engine untuk membaca file sensitif
- Mendapatkan flag yang disimpan di dalam lingkungan container

## Teknologi yang Digunakan

- Java 11
- Spring Boot
- Apache Velocity
- Docker
- Maven
- .NET 8 (untuk contoh exploit)

## Struktur Proyek

- [challenge/src/main/java/Main.java](challenge/src/main/java/Main.java): aplikasi Spring Boot utama dan logika rendering
- [challenge/src/main/resources/templates/index.html](challenge/src/main/resources/templates/index.html): halaman web dengan form input
- [Dockerfile](Dockerfile): instruksi build container
- [entrypoint.sh](entrypoint.sh): skrip startup container
- [config/supervisord.conf](config/supervisord.conf): konfigurasi supervisord untuk menjalankan aplikasi
- [build-docker.sh](build-docker.sh): script untuk build dan menjalankan container
- [exploit/Program.cs](exploit/Program.cs): contoh eksploit dalam bahasa C#
- [flagce8e14a90f.txt](flagce8e14a90f.txt): contoh flag yang disediakan dalam repository

## Prasyarat

Pastikan sistem Anda sudah memiliki:

- Docker
- Java 11 atau yang lebih baru
- Maven
- .NET SDK 8 atau yang lebih baru (opsional, jika ingin menjalankan contoh exploit)

## Menjalankan Aplikasi dengan Docker

Cara paling sederhana adalah menggunakan script build yang sudah disediakan.

```bash
./build-docker.sh
```

Script tersebut akan:

1. Menghapus container lama jika ada
2. Membangun image Docker
3. Menjalankan container pada port 1337

Setelah berjalan, buka alamat berikut di browser:

```text
http://127.0.0.1:1337/
```

## Menjalankan Aplikasi Secara Manual

Jika ingin menjalankan secara manual, gunakan perintah berikut:

```bash
docker build -t web_labyrinth_linguist .
docker run --name web_labyrinth_linguist --rm -p 1337:1337 -it web_labyrinth_linguist
```

## Menjalankan dari Source Tanpa Docker

Jika ingin menjalankan aplikasi langsung dari folder challenge:

```bash
cd challenge
mvn clean package
java -jar target/server.jar
```

Aplikasi akan berjalan pada port 1337.

## Cara Menguji Aplikasi

Kunjungi halaman utama lalu kirim input melalui parameter text. Contoh:

```bash
curl "http://127.0.0.1:1337/?text=hello"
```

## Contoh Eksploit

Contoh exploit sudah disediakan di [exploit/Program.cs](exploit/Program.cs). File tersebut mengirim payload ke aplikasi dan menampilkan respons dari server.

Untuk menjalankannya, gunakan:

```bash
cd exploit
dotnet run
```

## Catatan Penting

- Flag tidak selalu berada di path yang sama saat container dijalankan karena proses entrypoint dapat mengubah nama file flag secara acak.
- Challenge ini dibuat untuk keperluan pembelajaran dan keamanan aplikasi, sehingga sengaja mengandung celah yang dapat dieksploitasi.

## Troubleshooting

Jika aplikasi tidak berjalan:

- Pastikan port 1337 tidak sedang digunakan oleh aplikasi lain
- Pastikan Docker sudah berjalan dengan baik
- Periksa log container menggunakan perintah berikut:

```bash
docker logs web_labyrinth_linguist
```

## Ringkasan

Project ini merupakan contoh challenge web CTF sederhana yang menampilkan celah template injection pada aplikasi Spring Boot. File utama yang perlu diperhatikan adalah [challenge/src/main/java/Main.java](challenge/src/main/java/Main.java) dan [exploit/Program.cs](exploit/Program.cs).
