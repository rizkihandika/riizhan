// Soal 5 - Pola segitiga terbalik, angka genap diganti *
#include <iostream>
using namespace std;

int main()
{
    int n, i, j;

    cout << "Masukkan Jumlah Baris : ";
    cin >> n;

    for (i = n; i >= 1; i--)          // baris: dari n turun sampai 1
    {
        for (j = 1; j <= i; j++)      // kolom: angka 1 sampai i
        {
            if (j % 2 == 0)
                cout << "*";          // angka genap diganti *
            else
                cout << j;            // angka ganjil ditampilkan

            if (j < i)
                cout << " ";          // spasi di antara karakter
        }
        cout << endl;
    }

    return 0;
}
