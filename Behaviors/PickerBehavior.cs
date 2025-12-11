using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.Maui.Controls;

namespace BlueLineTransit_FinalProject.Behaviors
{
    public class PickerBehavior : Behavior<Picker>
    {
        protected override void OnAttachedTo(Picker picker)
        {
            base.OnAttachedTo(picker);
            picker.SelectedIndexChanged += OnPickerSelectedIndexChanged;
        }

        protected override void OnDetachingFrom(Picker picker)
        {
            base.OnDetachingFrom(picker);
            picker.SelectedIndexChanged -= OnPickerSelectedIndexChanged;
        }

        private void OnPickerSelectedIndexChanged(object sender, EventArgs e)
        {
            // Optional: Add any custom behavior here
        }
    }
}