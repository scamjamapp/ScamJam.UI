using System;
using System.Collections.Generic;
using System.Text;

namespace ScamJam.UI
{
    internal static class ScamJamModal
    {
        internal static void ShowErrorModal(string errorMessage, Exception e)
        {
            AntdUI.Modal.open(new AntdUI.Modal.Config(errorMessage, e.Message, AntdUI.TType.Error)
            {
                CancelText = null,
                OkText = "OK"
            });
        }

        internal static void ShowErrorModal(string errorMessage)
        {
            AntdUI.Modal.open(new AntdUI.Modal.Config(errorMessage, AntdUI.TType.Error)
            {
                CancelText = null,
                OkText = "OK"
            });
        }
    }
}
