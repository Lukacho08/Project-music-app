using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project
{
    internal class EventHandlerForKeys
    {
        public System.EventHandler ClickEvent;
        public void onClick()
        {
            ClickEvent.Invoke(this, EventArgs.Empty);
        }
    }
}
