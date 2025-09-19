/*
 * Created by SharpDevelop.
 * User: razvan
 * Date: 9/17/2025
 * Time: 4:23 PM
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace clanguage
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		public MainForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		void MainFormLoad(object sender, EventArgs e)
		{
	
		}
		//template
		public string[] tmp = {
			"","","","","","","","","",
			"","","","","","","","","",
			"","","","","","","","","",
			"","","","","","","","","",
		};
		//chapter
		public string[] chapters = {
			"tmp",
			"symbols","operators","accesstype","datatype",
			"charset","identificatori","keywords","comment","separatori","strutura",
			"tipdedate","variabile","preprocesare",
			"librari","read","write","format","expresii","operatori","referentiere","conversie","evaluare",
			"instructiuni","blocdeinstructiuni","if","switch","while","do-while","for",
			"file","tablou","matrice",
			"string","queue","stack","pointer",
			"struct","functii","constructor","destructor","call",
			"passby", "argeumente", "clasedememorare","scope","referinte",
			"declarare","definire","compilare","debug","make","linker","proiecte","ascii",
			"sistemedenumeratie","memoria","dateleinmemorie",
			"etapeledezvoltarii","standardlibrary","stl","algoritm",
			"c","c++","bazededate","sistemdeoperare","hardware","bios","firmware","kernel"
				
		};
		//datatypes
		public string[] datatype = {"void","int","double","float","char","string"};
		//accesstype
		public string[] accesstype = {"public","private"};
		//operators
		public string[] operators = {"+","-","*","/","=","<",">","!","?","&","|","%"};
		//simbols
		public string[] symbols = {";",":","'","\""," ",".",",","[","]","(",")","{","}","\\","~"};
		//keywords
		public string[] keywords = {
			
			"cdecl","_cdecl","__cdecl","char","close","const",
			"continue","_cs","__cs","default","delete","do",
			"double","_ds","__ds","else","enum","_es",
			"__es","_export","__export","extern","far","_far",
			"__far","_fastcall","__fastcall","float","for","friend",
			"goto","huge","_huge","__huge","if","inline",
			"int","interrupt","_interrupt","__interrupt","loadds","__loadds",
			"long","near","_near","__near","new","operator",
			"pascal","_pascal","__pascal","private","protected","public",
			"register","return","_saveregs","__saveregs","_seg","__seg",
			"short","signed","sizeof","_ss","__ss","static",
			"struct","switch","template","this","typedef","union",
			"unsigned","virtual","void","volatile","while"
			
		};
		void Button1Click(object sender, EventArgs e)
		{
			for(int i = 0 ; i < chapters.Length ; i++)
			{
				comboBox1.Items.Add(chapters[i]);
			}
		}
		void loadCB2(ref string [] sl)
		{
			comboBox2.Items.Clear();
			for(int i = 0 ; i < sl.Length ; i++)
			{
				comboBox2.Items.Add(sl[i]);
			}
		}
		void Button2Click(object sender, EventArgs e)
		{
			if(comboBox1.SelectedItem.ToString()=="keywords")
			{
				loadCB2(ref keywords);
			}
			if(comboBox1.SelectedItem.ToString()=="symbols")
			{
				loadCB2(ref symbols);
			}
			if(comboBox1.SelectedItem.ToString()=="datatype")
			{
				loadCB2(ref datatype);
			}
			if(comboBox1.SelectedItem.ToString()=="accesstype")
			{
				loadCB2(ref accesstype);
			}
			if(comboBox1.SelectedItem.ToString()=="operators")
			{
				loadCB2(ref operators);
			}
			if(comboBox1.SelectedItem.ToString()=="tmp")
			{
				loadCB2(ref tmp);
			}
		}
		void Button3Click(object sender, EventArgs e)
		{
			textBox1.Text += comboBox2.SelectedItem.ToString()+ " ";
		}
		void Button4Click(object sender, EventArgs e)
		{
			Clipboard.SetText(this.textBox1.Text);
			Text = "Copy to  CLipboard";
		}
		
		
		
		
	}
}
