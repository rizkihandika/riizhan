// Soal 1 - Input nama lengkap (getline) dan umur (cin)
#include <iostream>
#include <string>
using namespace std;

int main()
{
    string nama;
    int umur;

    cout << "Masukkan nama lengkap : ";
    getline(cin, nama);     // membaca satu baris penuh, spasi ikut terbaca
    cout << "Masukkan umur         : ";
    cin >> umur;            // membaca angka sampai spasi/Enter

    cout << endl;
    cout << "Halo, " << nama << "! Selamat datang." << endl;
    cout << "Umur Anda sekarang " << umur << " tahun." << endl;
    cout << "Tahun depan umur Anda " << umur + 1 << " tahun." << endl;

    return 0;
}
