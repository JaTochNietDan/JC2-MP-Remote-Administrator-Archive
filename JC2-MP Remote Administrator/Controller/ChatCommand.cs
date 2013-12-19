using JC2_MP_Remote_Administrator.Resource.String;
using JC2_MP_Remote_Administrator.View;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC2_MP_Remote_Administrator.Controller
{
    class ChatCommand
    {
        private Dictionary<string, Action<string[]>> cmds = 
            new Dictionary<string, Action<string[]>>();

        private frmMain fMain;

        public ChatCommand(frmMain f)
        {
            fMain = f;

            cmds[strings.Help] = Help;
        }

        private void Help(string[] args)
        {
            fMain.rtbChat.Print(
                strings.CommandList,
                Color.Indigo,
                "[" + strings.Help.ToUpper() + "]"
            );

            string commands = "";
            string last = cmds.Keys.Last();

            foreach(string cmd in cmds.Keys)
            {
                if (cmd == last)
                    commands += cmd;
                else
                    commands += cmd + ",";
            }

            fMain.rtbChat.Print(
                commands,
                Color.Indigo,
                "[" + strings.Help.ToUpper() + "]"
            );

            fMain.rtbChat.Print(
                strings.MoreCmdInfo,
                Color.Indigo,
                "[" + strings.Help.ToUpper() + "]"
            );
        }
        
        public void Parse(String text)
        {
            string cmd = GetCommand(text).Substring(1);

            if (!cmds.ContainsKey(cmd))
            {
                InvalidCommand(ChatCommand.GetCommand(text));
                return;
            }

            string[] parameters = null;

            if(text.IndexOf(' ') != -1)
                parameters = text.Substring(cmd.Length + 2).Split(' ');

            cmds[cmd].Invoke(parameters);
        }

        private void InvalidCommand(string cmd)
        {
            fMain.rtbChat.Print(
                String.Format(strings.CmdNotFound, cmd),
                Color.Red,
                "[" + strings.Error.ToUpper() + "]"
            );
        }

        public static bool IsCommand(String text)
        {
            return text.Length > 0 && text[0] == '/';
        }

        public static string GetCommand(string txt)
        {
            int index = txt.IndexOf(' ');
            string command = null;

            if (index == -1) command = txt.Substring(0, txt.Length);
            else command = txt.Substring(0, index);

            return command;
        }
    }
}