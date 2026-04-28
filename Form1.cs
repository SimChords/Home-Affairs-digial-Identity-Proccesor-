namespace HomeAffairsDigitalIdentityProcessor
{
    public partial class Form1 : Form
    {
        

        public Form1()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void txtResult_Load(object sender, EventArgs e)
        {

        }

        private void btnValidate_Click(object sender, EventArgs e)
        {
            CitizenProfile citizen = new CitizenProfile(
                txtName.Text,
                txtID.Text,
                cmbCitizenship.Text
            );

            txtResult.Text = citizen.ValidateID();


        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            CitizenProfile citizen = new CitizenProfile(
                txtName.Text,
                txtID.Text,
                cmbCitizenship.Text
            );



            txtResult.Text = citizen.GetProfileSummary();  

        }
    }
}
