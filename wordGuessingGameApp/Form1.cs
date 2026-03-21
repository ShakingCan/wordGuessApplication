using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace wordGuessingGameApp
{
    public partial class frmGuessWord : Form
    {
        public frmGuessWord()
        {
            InitializeComponent();
        }
        String word = "computer";

        private String RepeatedInput(String input)
        {
            StringBuilder inc = new StringBuilder();
            for (int i = 0; i < input.Length-2; i++)
            {
                inc.Append("?");
            }
            return inc.ToString();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
          
            
            StringBuilder displayword = new StringBuilder();
            displayword.Append(word[0] + RepeatedInput(word) + word[word.Length-1]);
            label1.Text = displayword.ToString();
 
        }

        private void button1_Click(object sender, EventArgs e)
        {
            String guesses = textBox1.Text;
            if (guesses.Equals(word))
            {
                MessageBox.Show("Correct guess!");
            }
            else
            {
                MessageBox.Show("Wrong guess!\nTry again");
                listBox1.Items.Add(guesses);
            }

        }
    }
}
