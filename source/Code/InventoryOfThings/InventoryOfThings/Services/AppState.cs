using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOfThings.Services
{
    public class AppState : IAppState
    {
        public string rfidTagId { get; private set; }

        public event Action OnChange;

        public void SetRfidCard(string rfidTagId)
        {
            this.rfidTagId = rfidTagId;
            NotifyStateChanged();
        }

        private void NotifyStateChanged() => OnChange?.Invoke();
    }
}
