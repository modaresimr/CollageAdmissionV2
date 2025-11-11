using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Threading;

namespace net.grool.util
{
	public partial class BrowserForm : Form
	{
		public BrowserForm()
		{
			InitializeComponent();
            webBrowser1.Width=1024;
            webBrowser1.Height = 1024;
			webBrowser1.DocumentCompleted += new WebBrowserDocumentCompletedEventHandler(webBrowser1_DocumentCompleted);

		}
		PicDoc picDoc = null;

		public PicDoc CurDoc
		{
			get { return picDoc; }
			set { picDoc = value; }
		}
		/// <summary>
		/// This method calls starts download of the page .
		/// </summary>
		/// <param name="url"></param>
		public void getImageFromUrl(string url)
		{

			try
			{
				this.webBrowser1.Url = new Uri(url);
                //webBrowser1.
			}
			catch (Exception ex)
			{

				

			}



		}
		/// <summary>
		/// This event handler is called after document is loaded in browser.
		/// We copy content of the invisible browser to new bitmap and pass it to PicDoc object which in turn will fire refreshPicture event.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void webBrowser1_DocumentCompleted(Object sender, WebBrowserDocumentCompletedEventArgs e)
		{

			try
			{

                Bitmap docImage = new Bitmap(1024, 1024);
				webBrowser1.DrawToBitmap(docImage, new Rectangle(webBrowser1.Location.X, webBrowser1.Location.Y, webBrowser1.Width, webBrowser1.Height));
				this.picDoc.Image = this.picDoc.getSizedImage(docImage);

			}
			catch (Exception ex)
			{
				
			}


		}

		

	}
}