using System;                               // Provides basic system types like double, string, EventArgs, etc.
using System.Drawing;                       // Provides drawing-related types like Point, Size, Font.
using System.Windows.Forms;                 // Provides Windows Forms UI elements like Form, Button, TextBox, Label.

namespace calculatorOriginal                 // Namespace to group related classes; must match Program.cs.
{
    public class CalculatorForm : Form      // CalculatorForm is a window; it inherits from Form (WinForms window class).
    {
        private Label lblExpression;        // Label to show the full expression, e.g. "12 + 3 =".

        private TextBox txtDisplay;         // TextBox to show the current number or result.

        private double firstNumber = 0;     // Stores the first number in the calculation (before the operator).
        private double secondNumber = 0;    // Stores the second number in the calculation (after the operator).
        private string operation = "";      // Stores the chosen operator: "+", "-", "*", or "/".
        private bool isNewEntry = true;     // True if the next digit should start a new number (clears the display first).

        public CalculatorForm()             // Constructor: runs when a new CalculatorForm is created.
        {
            this.Text = "Code-Only Calculator";              // Set the window title text.
            this.ClientSize = new Size(260, 320);            // Set the client area size of the window (width x height).
            this.FormBorderStyle = FormBorderStyle.FixedDialog; // Fix the window size so the user cannot resize it.
            this.MaximizeBox = false;                        // Disable the maximize button.
            this.StartPosition = FormStartPosition.CenterScreen; // Start the window centered on the screen.

            InitializeControls();                            // Call method to create and configure all controls.
        }

        private void InitializeControls()                    // Method that creates the label, display, and buttons.
        {
            // ===== Create expression label (small text above main display) =====
            lblExpression = new Label();                     // Create a new Label control.
            lblExpression.AutoSize = false;                  // We will set a fixed width/height manually.
            lblExpression.TextAlign = ContentAlignment.MiddleRight; // Align label text to the right side.
            lblExpression.Font = new Font("Segoe UI", 10);   // Set a small, readable font.
            lblExpression.Location = new Point(10, 5);       // Position label 10px from left, 5px from top of form.
            lblExpression.Size = new Size(230, 20);          // Set width 230px and height 20px.
            lblExpression.Text = "";                         // Start with empty text (no expression yet).

            this.Controls.Add(lblExpression);                // Add the label to the form so it appears on screen.

            // ===== Create main display textbox =====
            txtDisplay = new TextBox();                      // Create a new TextBox control.
            txtDisplay.Name = "txtDisplay";                  // Set the control name (not critical, but helpful).
            txtDisplay.ReadOnly = true;                      // Make it read-only so user types only via buttons.
            txtDisplay.Text = "0";                           // Initial display text is "0".
            txtDisplay.TextAlign = HorizontalAlignment.Right; // Align text to the right, like a real calculator.
            txtDisplay.Font = new Font("Segoe UI", 18);      // Use a larger font for numbers.
            txtDisplay.Location = new Point(10, 25);         // Position textbox 10px from left, 25px from top (below label).
            txtDisplay.Size = new Size(230, 40);             // Set width 230px and height 40px.

            this.Controls.Add(txtDisplay);                   // Add the textbox to the form.

            Size buttonSize = new Size(50, 40);              // Common size for all buttons: 50x40 pixels.

            // ===== Row 1: 7  8  9  / =====
            CreateDigitButton("7", 10, 75, buttonSize);      // Create digit button "7" at (10,75).
            CreateDigitButton("8", 70, 75, buttonSize);      // Create digit button "8" at (70,75).
            CreateDigitButton("9", 130, 75, buttonSize);     // Create digit button "9" at (130,75).
            CreateOperatorButton("/", 190, 75, buttonSize);  // Create operator button "/" at (190,75).

            // ===== Row 2: 4  5  6  * =====
            CreateDigitButton("4", 10, 125, buttonSize);     // Create digit button "4".
            CreateDigitButton("5", 70, 125, buttonSize);     // Create digit button "5".
            CreateDigitButton("6", 130, 125, buttonSize);    // Create digit button "6".
            CreateOperatorButton("*", 190, 125, buttonSize); // Create operator button "*".

            // ===== Row 3: 1  2  3  - =====
            CreateDigitButton("1", 10, 175, buttonSize);     // Create digit button "1".
            CreateDigitButton("2", 70, 175, buttonSize);     // Create digit button "2".
            CreateDigitButton("3", 130, 175, buttonSize);    // Create digit button "3".
            CreateOperatorButton("-", 190, 175, buttonSize); // Create operator button "-".

            // ===== Row 4: 0  C  =  + =====
            CreateDigitButton("0", 10, 225, buttonSize);     // Create digit button "0".

            Button btnClear = CreateButton("C", 70, 225, buttonSize); // Create clear button "C".
            btnClear.Click += BtnClear_Click;                // Attach event handler for clear button click.

            Button btnEquals = CreateButton("=", 130, 225, buttonSize); // Create equals button "=".
            btnEquals.Click += BtnEquals_Click;              // Attach event handler for equals button click.

            CreateOperatorButton("+", 190, 225, buttonSize); // Create operator button "+".
        }

        private Button CreateButton(string text, int x, int y, Size size) // Helper method to create a button.
        {
            Button btn = new Button();                       // Create new Button control.
            btn.Text = text;                                 // Set text shown on the button.
            btn.Font = new Font("Segoe UI", 14);             // Set font for button text.
            btn.Size = size;                                 // Set button size to given size.
            btn.Location = new Point(x, y);                  // Set button location using x and y coordinates.
            this.Controls.Add(btn);                          // Add button to the form so it appears.
            return btn;                                      // Return the button to caller (so they can attach events).
        }

        private void CreateDigitButton(string digit, int x, int y, Size size) // Creates a number button (0–9).
        {
            Button btn = CreateButton(digit, x, y, size);    // Create a button with the digit text.
            btn.Click += DigitButton_Click;                  // Attach common click handler for all digit buttons.
        }

        private void CreateOperatorButton(string opSymbol, int x, int y, Size size) // Creates operator button.
        {
            Button btn = CreateButton(opSymbol, x, y, size); // Create a button with the operator symbol.
            btn.Click += OperatorButton_Click;               // Attach common click handler for operator buttons.
        }

        private void DigitButton_Click(object sender, EventArgs e) // Handles clicks on digit buttons.
        {
            Button btn = (Button)sender;                     // Cast sender back to Button to know which digit was clicked.

            if (isNewEntry || txtDisplay.Text == "0")        // If starting a new number or display currently "0"...
            {
                txtDisplay.Text = "";                        // Clear the display text.
                isNewEntry = false;                          // Mark that we are now in the middle of typing a number.
            }

            txtDisplay.Text += btn.Text;                     // Append the clicked digit to the display.
        }

        private void OperatorButton_Click(object sender, EventArgs e) // Handles clicks on +, -, *, / buttons.
        {
            if (double.TryParse(txtDisplay.Text, out double valueFromDisplay)) // Try convert display text to double.
            {
                firstNumber = valueFromDisplay;              // If successful, store it as firstNumber.
            }
            else
            {
                firstNumber = 0;                             // If conversion fails, default to 0.
            }

            Button btn = (Button)sender;                     // Determine which operator button was clicked.
            operation = btn.Text;                            // Store operator symbol (e.g., "+", "-", "*", "/").

            lblExpression.Text = firstNumber.ToString() + " " + operation;
            // Show "firstNumber op" at top, e.g. "12 +" .

            isNewEntry = true;                               // Next digit typed will start a new number.
        }

        private void BtnEquals_Click(object sender, EventArgs e) // Handles click on "=" button.
        {
            if (!double.TryParse(txtDisplay.Text, out secondNumber)) // Try convert current display text to secondNumber.
            {
                txtDisplay.Text = "0";                       // If conversion fails, reset display to "0".
                return;                                      // Exit the method (cannot calculate).
            }

            double result = 0;                               // Variable to hold the calculation result.
            bool validOperation = true;                      // Flag to detect invalid operation (like divide by zero).

            switch (operation)                               // Decide what to do based on operator string.
            {
                case "+":                                    // If operator is "+"...
                    result = firstNumber + secondNumber;     // Add firstNumber and secondNumber.
                    break;
                case "-":                                    // If operator is "-"...
                    result = firstNumber - secondNumber;     // Subtract secondNumber from firstNumber.
                    break;
                case "*":                                    // If operator is "*"...
                    result = firstNumber * secondNumber;     // Multiply firstNumber by secondNumber.
                    break;
                case "/":                                    // If operator is "/"...
                    if (secondNumber == 0)                   // Check for division by zero.
                    {
                        txtDisplay.Text = "Error";           // Show error message in display.
                        lblExpression.Text = "";             // Clear expression label.
                        validOperation = false;              // Mark operation as invalid.
                    }
                    else
                    {
                        result = firstNumber / secondNumber; // Divide firstNumber by secondNumber.
                    }
                    break;
                default:                                     // If no operator was selected (user pressed "=" directly)...
                    result = secondNumber;                   // Just show the secondNumber as result.
                    break;
            }

            if (validOperation)                              // Only update display if operation was valid.
            {
                lblExpression.Text = firstNumber.ToString()  // Build full expression text.
                                    + " " + operation + " "  // Add operator with spaces.
                                    + secondNumber.ToString() // Add second number.
                                    + " =";                  // Add equals sign at the end.

                txtDisplay.Text = result.ToString();         // Show result in main display.
            }

            isNewEntry = true;                               // Next digit will start a new number entry.
        }

        private void BtnClear_Click(object sender, EventArgs e) // Handles click on "C" clear button.
        {
            txtDisplay.Text = "0";                           // Reset display to "0".
            lblExpression.Text = "";                         // Clear the expression label text.
            firstNumber = 0;                                 // Reset firstNumber to 0.
            secondNumber = 0;                                // Reset secondNumber to 0.
            operation = "";                                  // Clear stored operator.
            isNewEntry = true;                               // Mark that next digit is a new entry.
        }
    }

    internal static class Program                           // Program class contains the Main entry point.
    {
        [STAThread]                                         // Attribute required for Windows UI apps (single-threaded apartment).
        static void Main()                                  // Main method: first code that runs when app starts.
        {
            Application.EnableVisualStyles();               // Enable modern visual styles for controls.
            Application.SetCompatibleTextRenderingDefault(false); // Use default text rendering for controls.
            Application.Run(new CalculatorForm());          // Create and show a CalculatorForm, then start the message loop.
        }
    }
}