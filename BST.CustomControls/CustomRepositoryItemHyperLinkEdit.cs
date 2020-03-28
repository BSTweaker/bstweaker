using DevExpress.XtraEditors.Registrator;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraEditors.ViewInfo;

namespace CustomControls
{
	[UserRepositoryItem("Register")]
	public class CustomRepositoryItemHyperLinkEdit : RepositoryItemHyperLinkEdit
	{
		internal const string EditorName = "MyHyperLinkEdit";

		public override string EditorTypeName => "MyHyperLinkEdit";

		static CustomRepositoryItemHyperLinkEdit()
		{
			Register();
		}

		public static void Register()
		{
			EditorRegistrationInfo.Default.Editors.Add(new EditorClassInfo("MyHyperLinkEdit", typeof(MyHyperLinkEdit), typeof(CustomRepositoryItemHyperLinkEdit), typeof(HyperLinkEditViewInfo), new MyHyperLinkEditPainter(), true, null));
		}
	}
}
