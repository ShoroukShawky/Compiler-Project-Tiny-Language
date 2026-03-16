using System;
using System.Data;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WinFormsApp16
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
          
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {

                string keywords = @"\b(int|float|string|read|write|repeat|until|if|elseif|else|then|return|endl)\b";
                string identifiers = @"\b[a-zA-Z][a-zA-Z0-9]*\b";
                string numbers = @"\b[0-9]+(\.[0-9]+)?\b";
                string strings = "\".*?\"";
                string comments = @"/\*.*?\*/";

                string arithmeticOps = @"(\+|\-|\*|\/)";
                string assignment = @":=";
                string conditionOps = @"(<>|>|<|=)";
                string booleanOps = @"(&&|\|\|)";
                string symbols = @"[;{}(),]";

                string masterPattern = $@"{comments}|{strings}|{keywords}|{numbers}|{assignment}|{booleanOps}|{conditionOps}|{arithmeticOps}|{identifiers}|{symbols}";

                string inputString = textBox1.Text + " ";

                DataTable dt = new DataTable();
                dt.Columns.Add("Lexeme");
                dt.Columns.Add("Token Type");

               
                MatchCollection matches = Regex.Matches(inputString, masterPattern);

                int state = 0;
                string currentLexeme = "";
                foreach (Match m in matches)
                {
                    string lex = m.Value;
                    string type = "";

                    if (Regex.IsMatch(lex, comments))
                        type = "Comment";

                    else if (Regex.IsMatch(lex, strings))
                        type = "String";

                    else if (Regex.IsMatch(lex, keywords))
                        type = "Keyword";

                    else if (Regex.IsMatch(lex, numbers))
                        type = "Number";

                    else if (Regex.IsMatch(lex, booleanOps))
                        type = "Boolean_Operator";

                    else if (Regex.IsMatch(lex, assignment))
                        type = "Assignment_Operator";


                    else if (Regex.IsMatch(lex, conditionOps))
                        type = "Condition_Operator";

                    else if (Regex.IsMatch(lex, arithmeticOps))
                        type = "Arithmetic_Operator";

                    else if (Regex.IsMatch(lex, identifiers))
                        type = "Identifier";

                    
                   

                    else if (lex == ";")
                        type = "Semicolon";

                    else if (lex == "(")
                        type = "Left_Paren";

                    else if (lex == ")")
                        type = "Right_Paren";

                    else if (lex == "{")
                        type = "Left_Brace";

                    else if (lex == "}")
                        type = "Right_Brace";

                    else if (lex == ",")
                        type = "Comma";

                    else
                        type = "Unknown";

                    dt.Rows.Add(lex, type);
                }


                dataGridView1.DataSource = dt;
               

            }
            catch (Exception ex)
            {
                MessageBox.Show("Something wrong !!" + ex.Message);
            }
        } 

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
    } 
} 