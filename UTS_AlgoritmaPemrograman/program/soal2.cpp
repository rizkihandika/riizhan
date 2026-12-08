// Soal 2 - Menghitung nilai akhir dan grade mahasiswa
#include <iostream>
#include <iomanip>
using namespace std;

int main()
{
    float tugas, uts, uas, nilaiAkhir;
    char grade;

    cout << "Masukkan nilai tugas : ";
    cin >> tugas;
    cout << "Masukkan nilai UTS   : ";
    cin >> uts;
    cout << "Masukkan nilai UAS   : ";
    cin >> uas;

    // 30% tugas + 30% UTS + 40% UAS
    nilaiAkhir = 0.3 * tugas + 0.3 * uts + 0.4 * uas;

    if (nilaiAkhir >= 85)
        grade = 'A';
    else if (nilaiAkhir >= 70)
        grade = 'B';
    else if (nilaiAkhir >= 55)
        grade = 'C';
    else
        grade = 'D';

    cout << fixed << setprecision(2);   // 2 angka di belakang koma
    cout << endl;
    cout << "Nilai akhir : " << nilaiAkhir << endl;
    cout << "Grade       : " << grade << endl;

    if (grade == 'D')
        cout << "Keterangan  : TIDAK LULUS" << endl;
    else
        cout << "Keterangan  : LULUS" << endl;

    return 0;
}
