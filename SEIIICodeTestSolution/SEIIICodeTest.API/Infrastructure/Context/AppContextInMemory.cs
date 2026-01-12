using SEIIICodeTest.API.Domain.Models;
using System.Collections.Concurrent;

namespace SEIIICodeTest.API.Infrastructure.Context
{
    public class AppContextInMemory()
    {
        #region privates
        private readonly ConcurrentDictionary<Guid, User> _users = [];
        private readonly ConcurrentDictionary<Guid, CbsaRanking> _cbsaRankings =[];
        #endregion

        #region Read-only snapshots for safe enumeration

        public IReadOnlyCollection<User> Users => [.. _users.Values];
        public IReadOnlyCollection<CbsaRanking> CbsaRankings => [.. _cbsaRankings.Values];

        #endregion

        #region User helpers
        public bool TryGetUser(Guid id, out User? user) => _users.TryGetValue(id, out user);

        public User AddOrUpdateUser(User user)
        {
            ArgumentNullException.ThrowIfNull(user);

            if (user.Id == Guid.Empty) 
            {
                user.Id = Guid.NewGuid();
            } 

            // Ensure collections are non-null
            user.SelectedProjects ??= [];
            user.SavedSites ??= [];

            _users.AddOrUpdate(user.Id, user, (_, _) => user);

            return user;
        }
        #endregion

        #region CBSA Ranking helpers

        public bool TryGetCbsaRanking(Guid id, out CbsaRanking? ranking) => _cbsaRankings.TryGetValue(id, out ranking);

        public CbsaRanking AddOrUpdateCbsaRanking(CbsaRanking ranking)
        {
            ArgumentNullException.ThrowIfNull(ranking);

            if (ranking.Id == Guid.Empty)
            {
                ranking.Id = Guid.NewGuid();
            }

            _cbsaRankings.AddOrUpdate(ranking.Id, ranking, (_, _) => ranking);

            return ranking;
        }

        public bool TryRemoveCbsaRanking(Guid id, out CbsaRanking? removed) => _cbsaRankings.TryRemove(id, out removed);

        #endregion

    }
}
