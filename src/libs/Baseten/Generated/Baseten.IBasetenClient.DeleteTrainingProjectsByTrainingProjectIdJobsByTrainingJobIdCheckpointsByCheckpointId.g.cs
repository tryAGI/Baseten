#nullable enable

namespace Baseten
{
    public partial interface IBasetenClient
    {
        /// <summary>
        /// Deletes a training job checkpoint<br/>
        /// Deletes a training job checkpoint and, in the background, its files. It's refused while the checkpoint is deployed, is the base model of a Loops trainer or sampler, is being copied for a deployment, or has its files inside another checkpoint of the job. It's also refused until the job's checkpoint upload is confirmed as finished, about an hour after the job stops.
        /// </summary>
        /// <param name="trainingProjectId"></param>
        /// <param name="trainingJobId"></param>
        /// <param name="checkpointId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        /// <remarks>
        /// curl --request DELETE \<br/>
        /// --url https://api.baseten.co/v1/training_projects/{training_project_id}/jobs/{training_job_id}/checkpoints/{checkpoint_id} \<br/>
        /// --header "Authorization: Bearer $BASETEN_API_KEY"
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Baseten.TrainingJobCheckpointTombstoneV1> DeleteTrainingProjectsByTrainingProjectIdJobsByTrainingJobIdCheckpointsByCheckpointIdAsync(
            string trainingProjectId,
            string trainingJobId,
            string checkpointId,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Deletes a training job checkpoint<br/>
        /// Deletes a training job checkpoint and, in the background, its files. It's refused while the checkpoint is deployed, is the base model of a Loops trainer or sampler, is being copied for a deployment, or has its files inside another checkpoint of the job. It's also refused until the job's checkpoint upload is confirmed as finished, about an hour after the job stops.
        /// </summary>
        /// <param name="trainingProjectId"></param>
        /// <param name="trainingJobId"></param>
        /// <param name="checkpointId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Baseten.ApiException"></exception>
        /// <remarks>
        /// curl --request DELETE \<br/>
        /// --url https://api.baseten.co/v1/training_projects/{training_project_id}/jobs/{training_job_id}/checkpoints/{checkpoint_id} \<br/>
        /// --header "Authorization: Bearer $BASETEN_API_KEY"
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Baseten.AutoSDKHttpResponse<global::Baseten.TrainingJobCheckpointTombstoneV1>> DeleteTrainingProjectsByTrainingProjectIdJobsByTrainingJobIdCheckpointsByCheckpointIdAsResponseAsync(
            string trainingProjectId,
            string trainingJobId,
            string checkpointId,
            global::Baseten.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}