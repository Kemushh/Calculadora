using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Data;

namespace Calculadora
{
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));


        public MainWindow()
        {
            InitializeComponent();

            DataContext = this;

            refreshPreview();
        }

        private float? resultado;

        private string _terms = "+0";
        public string Terms
        {
            get { return _terms; }
            set
            {
                _terms = value;
                OnPropertyChanged("Terms");
            }
        }

        private string _preview = "0";
        public string Preview
        {
            get { return _preview; }
            set
            {
                _preview = value;
                OnPropertyChanged("Preview");
            }
        }

        /*************  {  Kobadashi  }     ***************/  
        private void refreshPreview()
        {
            MatchCollection coincidencias = Regex.Matches(Terms, @"[*\/\+\-]");
            if (coincidencias.Count >= 2)
            {
                try
                {

                    DataTable table = new DataTable();
                    var x = table.Compute(Terms, "");
                    Preview = x.ToString();
                }
                catch (System.Data.SyntaxErrorException e) { }
            }
        }

        private void checkSintax()
        {
            if (Terms == "Syntax ERROR!")
            {
                Terms = "+0";
                Preview = "0";
            }
        }

        private void equalsSyntax()
        {
            DataTable table = new DataTable();
            var x = table.Compute(Terms, "");
            if (x.ToString() != "NaN" && x.ToString() != "Syntax ERROR!")
            {
                resultado = float.Parse(x.ToString());
                Preview = Terms.Substring(1, Terms.Length - 1);
                refreshPreview();
            }
            else
            {
                resultado = null;
                Terms = "+0";
            }
        }

        private void equalsResult()
        {
            if (resultado.ToString().Substring(0, 1) == "-")
                Terms = resultado.ToString();
            else
                Terms = string.Concat("+", resultado.ToString());
        }

        /*************  {  Tohru  }     ***************/
        private void Button_WriteNumber(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            string id = btn.Content?.ToString();
            Console.WriteLine(resultado.ToString());
            Console.WriteLine(Terms.Substring(1, Terms.Length - 1));
            if (resultado.ToString() != Terms.Substring(1, Terms.Length - 1) || resultado.ToString() == "0" )
            {
                checkSintax();
                Terms = string.Concat(Terms, id);
                refreshPreview();
            }
        }

        private void Button_Operator(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            string id = btn.Content?.ToString();
            checkSintax();
            string x = Terms.Substring(Terms.Length - 1, 1);
            if (x == "/" || x == "*" || x == "-" || x == "+") { }
            else Terms = string.Concat(Terms, id);
        }

        private void Button_Equals(object sender, RoutedEventArgs e)
        {
            refreshPreview();
            try
            {
                equalsSyntax();
            }
            catch (System.Data.SyntaxErrorException ex)
            {
                Console.WriteLine($"ERROR: {ex}");
                Preview = string.Empty;
                Terms = "Syntax ERROR!";
            }
            try
            {
                equalsResult();
            }
            catch (System.ArgumentOutOfRangeException a)
            {
                Console.WriteLine($"ERROR: {a}");
            }
        }
        private void Button_Clear(object sender, RoutedEventArgs e)
        {
            Terms = "+0";
            Preview = "0";
            resultado = 0;
            refreshPreview();
        }
    }
}