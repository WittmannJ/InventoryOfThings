using Blazor.Fluxor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryOfThings.Store.App
{
    public class RfidScanReducer : Reducer<AppState, RfidScanAction>
    {
        public override AppState Reduce(AppState state, RfidScanAction action)
        {
            //return new AppState(state.currentRfidTagId);
            return new AppState($"{action.newRfidTagId}");

        }
    }
}
