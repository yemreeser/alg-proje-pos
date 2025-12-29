using System;

class Program
{
	static void Main(string[] args)
	{
		// 1. Şifre Giriş Bölümü
		string dogruSifre = "1234";
		Console.WriteLine("=== POS TERMINALINE HOS GELDINIZ ===");
		Console.Write("Lutfen Personel Sifresini Giriniz: ");
		string girilenSifre = Console.ReadLine();

		if (girilenSifre == dogruSifre)
		{
			Console.Clear();
			Console.WriteLine("Giris Basarili!\n");

			// 2. Tutar Girişi
			Console.Write("Odenecek Toplam Tutari Giriniz (TL): ");
			double tutar = Convert.ToDouble(Console.ReadLine());

			// 3. Menü Seçimi
			Console.WriteLine("\n--- ODEME YONTEMI SECIN ---");
			Console.WriteLine("1) Kredi Karti");
			Console.WriteLine("2) Banka Karti (Hesap Karti)");
			Console.Write("Seciminiz (1/2): ");
			string secim = Console.ReadLine();

			// 4. İşlem Sonu
			Console.Clear();
			Console.WriteLine("Islem Ozeti:");
			Console.WriteLine("-------------------------");

			if (secim == "1")
				Console.WriteLine("Odeme Turu: Kredi Karti");
			else
				Console.WriteLine("Odeme Turu: Banka Karti");

			Console.WriteLine("Tutar: " + tutar + " TL");
			Console.WriteLine("-------------------------");
			Console.WriteLine("ISLEM ONAYLANDI. FIŞINIZI ALINIZ.");
		}
		else
		{
			Console.WriteLine("Hatalı Sifre! Cihaz Bloke Edildi.");
		}

		// Program hemen kapanmasın diye:
		Console.WriteLine("\nCikmak icin bir tusa basin...");
		Console.ReadKey();
	}
}