
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace KatalogOkienkowy
{
    public partial class MainWindow : Window
    {
        private List<Product> products;

        public MainWindow()
        {
            InitializeComponent();

            products = new List<Product>
{
    new Product("Procesor AMD Ryzen 5", 899.00, "Procesory", 10),
    new Product("Karta graficzna RTX 4060", 1499.00, "Karty graficzne", 5),
    new Product("Płyta główna MSI B550", 499.00, "Płyty główne", 8),
    new Product("Pamięć RAM DDR4 16GB", 199.00, "Pamięci RAM", 15),
    new Product("Dysk SSD 1TB", 299.00, "Dyski SSD", 12)
};
            EtykietaLiczby.Text =
                $" {products.Count}";

            EtykietaMagazynu.Text =
      $"{Product.ObliczWartoscMagazynu(products):F2} zł";
            ButtonDodaj.IsEnabled = false;
            GenerujPodglad();


        }
        private void AktualizujStatystyki()
        {
            EtykietaLiczby.Text = products.Count.ToString();
            EtykietaMagazynu.Text = $"{Product.ObliczWartoscMagazynu(products):f2} zł";
            ButtonUsun.IsEnabled = products.Count > 0;
        }
        private void ZamknijOkno(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void UsunProdukt(object sender, RoutedEventArgs e)
        {
            // Sprawdzamy, czy lista jest pusta
            if (products.Count == 0)
            {
                MessageBox.Show("Nie ma produktów do usunięcia!",
                                "Informacja",
                                MessageBoxButton.OK,
                                MessageBoxImage.Information);
                return;
            }

            // Pobieramy ostatni produkt z listy
            Product produkt = products[products.Count - 1];

            // Pytamy, czy na pewno usunąć produkt
            MessageBoxResult wynik = MessageBox.Show(
                $"Czy na pewno usunąć produkt: {produkt.Nazwa}?",
                "Usuwanie produktu",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (wynik == MessageBoxResult.Yes)
            {
                products.RemoveAt(products.Count - 1);
                AktualizujStatystyki();
                ButtonUsun.IsEnabled = products.Count > 0;
            }
        }


        private void NowyProduktZmianaKategorii(object sender, SelectionChangedEventArgs e)
        {
            SprawdzDaneProduktu();
            GenerujPodglad();
        }

        private void ZmianaDostepnosci(object sender, RoutedEventArgs e)
        {
            CheckBoxDostepny.Content = CheckBoxDostepny.IsChecked == true ? "Tak" : "Nie";
            GenerujPodglad();
        }

        private void ZmianaTekstu(object sender, TextChangedEventArgs e)
        {
            SprawdzDaneProduktu();
            GenerujPodglad();
        }

        private bool SprawdzDaneProduktu()
        {
            bool poprawnaNazwa = !string.IsNullOrWhiteSpace(TextBoxNazwaProduktu.Text);
            bool poprawnaCena = double.TryParse(TextBoxCenaProduktu.Text, out double cena) &&
                                double.IsFinite(cena) && cena >= 0;
            bool poprawnaIlosc = int.TryParse(TextBoxIloscProduktu.Text, out int ilosc) && ilosc >= 0;

            TextBoxNazwaProduktu.Background = poprawnaNazwa ? System.Windows.Media.Brushes.White : System.Windows.Media.Brushes.MistyRose;
            TextBoxCenaProduktu.Background = poprawnaCena ? System.Windows.Media.Brushes.White : System.Windows.Media.Brushes.MistyRose;
            TextBoxIloscProduktu.Background = poprawnaIlosc ? System.Windows.Media.Brushes.White : System.Windows.Media.Brushes.MistyRose;

            bool poprawnaKategoria = ComboBoxKategoria.SelectedItem is ComboBoxItem;
            ButtonDodaj.IsEnabled = poprawnaNazwa && poprawnaCena && poprawnaIlosc && poprawnaKategoria;
            return ButtonDodaj.IsEnabled;
        }

        private void GenerujPodglad()
        {
            string kategoria = (ComboBoxKategoria.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Brak";
            string dostepnosc = CheckBoxDostepny.IsChecked == true ? "Tak" : "Nie";

            EtykietaPodglad.Text =
                $"Nazwa: {TextBoxNazwaProduktu.Text},\n" +
                $"Cena: {TextBoxCenaProduktu.Text},\n" +
                $"Ilość: {TextBoxIloscProduktu.Text},\n" +
                $"Kategoria: {kategoria},\n" +
                $"Dostępny: {dostepnosc}";
        }

        private void DodajProdukt(object sender, RoutedEventArgs e)
        {
            if (!SprawdzDaneProduktu())
            {
                MessageBox.Show("Uzupełnij poprawnie wszystkie pola produktu.",
                                "Nieprawidłowe dane",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                return;
            }

            ComboBoxItem wybranaKategoria = (ComboBoxItem)ComboBoxKategoria.SelectedItem;
            Product produkt = new Product(
                TextBoxNazwaProduktu.Text.Trim(),
                double.Parse(TextBoxCenaProduktu.Text),
                wybranaKategoria.Content.ToString() ?? "Brak kategorii",
                int.Parse(TextBoxIloscProduktu.Text));
            produkt.Dostepny = CheckBoxDostepny.IsChecked == true;
            products.Add(produkt);
            AktualizujStatystyki();
            WyczyscFormularz();
        }

        private void WyczyscFormularz()
        {
            TextBoxNazwaProduktu.Text = string.Empty;
            TextBoxCenaProduktu.Text = string.Empty;
            TextBoxIloscProduktu.Text = string.Empty;
            ComboBoxKategoria.SelectedIndex = -1;
            CheckBoxDostepny.IsChecked = false;
            EtykietaPodglad.Text = string.Empty;
            TextBoxNazwaProduktu.Focus();
        }

        private void ZamykanieOkna(object sender, System.ComponentModel.CancelEventArgs e)
        {
            // to tylko wyświetli okienko ale nie zrobi nic z informacją zwrotną
            //MessageBox.Show("Zamknąć katalog?", "Zamykanie", MessageBoxButton.YesNo, MessageBoxImage.Question);
            //to samo ale odbieramy wynik
            MessageBoxResult result = MessageBox.Show("Zamknąć katalog?",
                                                    "Zamykanie",
                                                    MessageBoxButton.YesNo,
                                                    MessageBoxImage.Question);
            //jeśli kliknięto "Nie" to anulujemy zamykanie okna
            if (result == MessageBoxResult.No)
            {
                e.Cancel = true; //zdarzenie zamykania okna zostaje anulowane
            }
        }
    }
}