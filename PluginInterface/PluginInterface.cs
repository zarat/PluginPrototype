using System;
using System.Windows.Forms;

namespace PluginInterface
{
	public interface IPlugin
	{
		IPluginHost Host {get;set;}
		
		string Name {get;}
		string Description {get;}
		string Author {get;}
		string Version {get;}
		
		System.Windows.Forms.UserControl MainInterface {get;}

        void Initialize();
		void Dispose();
	
	}
	
	public interface IPluginHost
	{
		void Feedback(string Feedback, IPlugin Plugin);
        IPlugin GetPlugin(string name);
    }

	public interface IPlugin1Functions
	{
	    string GetText();
	    void SetText(string text);
	    void ClearText();
	    int Addiere(int a, int b);
	}
}
