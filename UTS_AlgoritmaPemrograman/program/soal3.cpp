// Soal 3 - Program yang sudah diperbaiki
#include <iostream>
using namespace std;

int main()
{
    int angka;
    cout << "Masukkan angka: ";
    cin >> angka;
    if (angka > 0)
    {
        cout << "Positif" << endl;
    }
    else if (angka == 0)
        cout << "Nol" << endl;
    else
        cout << "Negatif" << endl;
    return 0;
}
