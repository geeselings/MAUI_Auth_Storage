namespace MauiAuthStoreApp
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void OnLoginClicked(object sender, EventArgs e)
        {
            string username = txtUserName.Text;
            string password = txtPassword.Text;

            var userAuth = new DataAccess.UserAuthentication();

            bool isAuthenticated = userAuth.AuthenticateUser(username, password);

            if (isAuthenticated)
            {
                Navigation.PushAsync(new ItemPage());
            } else
            {
                DisplayAlert("Error", "Invalid username or password", "OK");
            }
        }

        private void OnCancelClicked(object sender, EventArgs e)
        {
            txtUserName.Text = String.Empty;
            txtPassword.Text = String.Empty;
        }
    }
}
