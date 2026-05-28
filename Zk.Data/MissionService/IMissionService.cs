using Zk.Core.UnitSyncLib;
using Zk.Data.Ef;

namespace Zk.Data.MissionService
{
	public interface IMissionService
	{
		void DeleteMission(int missionID, string author, string password);

		void UndeleteMission(int missionID, string author, string password);

		Mission GetMission(string missionName);

		Mission GetMissionByID(int missionID);

		IEnumerable<Mission> ListMissionInfos();

		void SendMission(Mission mission, List<MissionSlot> slots, string author, string password, Mod modInfo);


	}
}
