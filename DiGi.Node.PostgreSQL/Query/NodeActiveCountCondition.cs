namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the SQL that counts the unfinished jobs of the account <c>@user_id</c>. A workflow counts as one, and the jobs it made do not (D87).
        /// </summary>
        /// <returns>The scalar query.</returns>
        public static string NodeActiveCountCondition()
        {
            return $"(SELECT (SELECT count(*) FROM {Constants.TableName.Job} WHERE user_id = @user_id AND workflow_id IS NULL AND status < 10 AND status <> 6) + (SELECT count(*) FROM {Constants.TableName.Workflow} WHERE owner_user_id = @user_id AND status < 10 AND status <> 6))";
        }
    }
}
