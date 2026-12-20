export interface StoryChatRequest {
  childId: string;
  characterIds: string[];
  storyTitle: string;
  storyId?: string;
  request: string;
}
