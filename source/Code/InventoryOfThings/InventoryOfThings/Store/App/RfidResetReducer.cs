using System;
using Blazor.Fluxor;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOfThings.Store.App
{
    public class RfidResetReducer : Reducer<AppState, RfidResetAction>
    {
        public override AppState Reduce(AppState state, RfidResetAction action)
        {
            //return new AppState(state.currentRfidTagId);
            return new AppState(string.Empty);

        }
    }
}
