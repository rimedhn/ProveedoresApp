using ProveedoresApp.ViewModels;

namespace ProveedoresApp.Views
{
    public partial class ProveedoresPage : ContentPage
    {
        public ProveedoresPage()
        {
            InitializeComponent();
            BindingContext = new ProveedoresViewModel();
        }
    }
}