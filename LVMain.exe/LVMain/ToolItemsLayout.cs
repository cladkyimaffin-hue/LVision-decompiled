namespace LVMain;

public class ToolItemsLayout
{
	private SerializableDictionary<Action> m_CustomActions;

	private SerializableDictionary<GroupCategory> m_Categories;

	private SerializableDictionary<CommandGroup> m_CommandGroups;

	public SerializableDictionary<Action> CustomActions
	{
		get
		{
			if (m_CustomActions == null)
			{
				m_CustomActions = new SerializableDictionary<Action>();
			}
			return m_CustomActions;
		}
		set
		{
			m_CustomActions = value;
		}
	}

	public SerializableDictionary<GroupCategory> Categories
	{
		get
		{
			if (m_Categories == null)
			{
				m_Categories = new SerializableDictionary<GroupCategory>();
			}
			return m_Categories;
		}
		set
		{
			m_Categories = value;
		}
	}

	public SerializableDictionary<CommandGroup> CommandGroups
	{
		get
		{
			if (m_CommandGroups == null)
			{
				m_CommandGroups = new SerializableDictionary<CommandGroup>();
			}
			return m_CommandGroups;
		}
		set
		{
			m_CommandGroups = value;
		}
	}
}
