// Soal 4 - Jumlah, rata-rata, dan bilangan terbesar dengan for
#include <iostream>
#include <iomanip>
using namespace std;

int main()
{
    int n, i, bil, jumlah, terbesar;
    float rata;

    cout << "Masukkan jumlah bilangan (n) : ";
    cin >> n;

    if (n <= 0)
    {
        cout << "Nilai n harus lebih dari 0." << endl;
        return 0;
    }

    jumlah = 0;
    terbesar = 0;
    for (i = 1; i <= n; i++)
    {
        cout << "Bilangan ke-" << i << " : ";
        cin >> bil;
        jumlah = jumlah + bil;
        if (i == 1 || bil > terbesar)   // bilangan pertama jadi patokan
            terbesar = bil;
    }

    rata = (float) jumlah / n;

    cout << endl;
    cout << "Jumlah            : " << jumlah << endl;
    cout << fixed << setprecision(2);
    cout << "Rata-rata         : " << rata << endl;
    cout << "Bilangan terbesar : " << terbesar << endl;

    return 0;
}
