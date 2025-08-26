using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class textBox_numberBlocker : Form
    {
        public textBox_numberBlocker()
        {
            InitializeComponent();
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {                                    //char.IsDigit(e.KeyChar)type letter not number     
            if (!char.IsControl(e.KeyChar)&& !char.IsDigit(e.KeyChar)) { 
            e.Handled = true;



                // Regex symbols and examples in C#

                // .      - Any character except newline
                Regex.IsMatch("abc", "a.c"); // true

                // ^      - Start of string
                Regex.IsMatch("abc", "^a"); // true

                // $      - End of string
                Regex.IsMatch("abc", "c$"); // true

                // *      - Zero or more
                Regex.IsMatch("abbbbc", "ab*c"); // true

                // +      - One or more
                Regex.IsMatch("abbbc", "ab+c"); // true

                // ?      - Zero or one
                Regex.IsMatch("ac", "ab?c"); // true

                // {n}    - Exactly n times
                Regex.IsMatch("aaab", "a{3}b"); // true

                // {n,}   - At least n times
                Regex.IsMatch("aaaab", "a{3,}b"); // true

                // {n,m}  - Between n and m times
                Regex.IsMatch("aaab", "a{2,3}b"); // true

                // []     - Any character in set
                Regex.IsMatch("a1b", "[0-9]"); // true

                // [^]    - Any character not in set
                Regex.IsMatch("abc", "[^a]"); // true for 'b' and 'c'

                // |      - OR
                Regex.IsMatch("cat", "cat|dog"); // true

                // ()     - Grouping
                Regex.IsMatch("abc", "(ab)c"); // true

                // \d     - Digit
                Regex.IsMatch("1", @"\d"); // true

                // \D     - Non-digit
                Regex.IsMatch("a", @"\D"); // true

                // \w     - Word character (alphanumeric or _)
                Regex.IsMatch("a", @"\w"); // true

                // \W     - Non-word character
                Regex.IsMatch("!", @"\W"); // true

                // \s     - Whitespace
                Regex.IsMatch(" ", @"\s"); // true

                // \S     - Non-whitespace
                Regex.IsMatch("a", @"\S"); // true

                // \b     - Word boundary
                Regex.IsMatch("cat", @"\bcat\b"); // true

                // \B     - Non-word boundary
                Regex.IsMatch("catalog", @"\Bcat"); // true

                // Escape special characters with \
                Regex.IsMatch("a+b", @"a\+b"); // true
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == string.Empty) { 
          errorProvider1.SetError(textBox1, "Please enter number");
                return;

            }
            if(textBox2.Text == string.Empty){
                errorProvider1.SetError(textBox2, "PLease enter email");
                return;
            }


            //angeles.johnandrei@colm.edu.com.ph @"^[^@\s]+@[^@\s]+\.[^@\s]+$"
            //angeles.johnandrei@colm.edu
            //^[^@\s]+@[^@\s]+\.[^@\s]+\.$ slash. any character except newline

            // angeles.johnandrei@gmail.com
            if (!Regex.IsMatch(textBox2.Text, @"^[^@\s]+@gmail\.com$"))
            {
                errorProvider1.SetError(textBox2, "Please enter a valid @gmail.com email address.");
            }
            else
            {
                errorProvider1.SetError(textBox2, "");
                MessageBox.Show("Success");
                this.Close();
            }
        }
    }
}
