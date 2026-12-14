using NUnit.Framework;

namespace ElevenLabs.Tests;

/// <summary>
/// Round-trip coverage for <c>global::ElevenLabs.PodcastProjectResponseModel</c>.
/// </summary>
/// <remarks>
/// Asserts the wire document the model was built from comes back out of it unchanged — not merely
/// that serialization runs. Starting from JSON rather than from a constructed instance is what
/// makes one emitter cover both output modes: the legacy positional record and the fernMode
/// `required`/`init` record are constructed differently but deserialize from the same document, so
/// nothing here has to know which shape it is looking at. It is also the stronger assertion, since
/// a property whose C# name diverges from its wire name fails this and would pass a test that only
/// compared an instance to itself.
/// </remarks>
[TestFixture]
public class PodcastProjectResponseModelTest
{
    [Test]
    public void RoundTripsThroughTheWireDocument()
    {
        const string wire =
            "{\"project\":{\"project_id\":\"project_id\",\"name\":\"name\",\"create_date_unix\":9,\"created_by_user_id\":\"created_by_user_id\",\"default_title_voice_ref_id\":\"default_title_voice_ref_id\",\"default_paragraph_voice_ref_id\":\"default_paragraph_voice_ref_id\",\"default_model_id\":\"default_model_id\",\"last_conversion_date_unix\":4,\"can_be_downloaded\":true,\"title\":\"title\",\"author\":\"author\",\"description\":\"description\",\"genres\":[\"genres\"],\"cover_image_url\":\"cover_image_url\",\"target_audience\":\"children\",\"language\":\"language\",\"content_type\":\"content_type\",\"original_publication_date\":\"original_publication_date\",\"mature_content\":true,\"isbn_number\":\"isbn_number\",\"volume_normalization\":true,\"state\":\"creating\",\"access_level\":\"admin\",\"fiction\":\"fiction\",\"quality_check_on\":false,\"quality_check_on_when_bulk_convert\":false,\"creation_meta\":{\"creation_progress\":5.7,\"status\":\"draft\",\"type\":\"blank\"},\"source_type\":\"blank\",\"chapters_enabled\":false,\"captions_enabled\":false,\"caption_style\":{\"template\":{\"key\":\"key\",\"label\":\"label\",\"requires_high_fps\":false},\"text_font\":\"text_font\",\"text_scale\":3.06,\"text_color\":\"text_color\",\"text_align\":\"start\",\"text_style\":\"normal\",\"text_weight\":\"normal\",\"text_transform\":\"none\",\"text_blend_mode\":\"normal\",\"text_shadow\":{\"enabled\":true,\"color\":\"color\",\"opacity\":8.16,\"blur\":9.65,\"offset_x\":6.04,\"offset_y\":9.76},\"text_outline\":{\"enabled\":true,\"color\":\"color\",\"opacity\":8.28,\"width\":5.65},\"background_enabled\":false,\"background_color\":\"background_color\",\"background_opacity\":7.33,\"background_blur\":8.59,\"background_border_radius\":1.83,\"word_highlights_enabled\":false,\"word_highlights_color\":\"word_highlights_color\",\"word_highlights_background_color\":\"word_highlights_background_color\",\"word_highlights_opacity\":4.2,\"word_highlights_border_radius\":2.37,\"word_highlights_blur\":5.39,\"section_animation\":{\"enter_type\":\"none\",\"exit_type\":\"none\"},\"word_animation\":{\"enter_type\":\"none\",\"exit_type\":\"none\"},\"character_animation\":{\"enter_type\":\"none\",\"exit_type\":\"none\"},\"cursor_enabled\":false,\"width_pct\":1.75,\"horizontal_placement\":{\"align\":\"left\",\"translate_pct\":1.2},\"vertical_placement\":{\"align\":\"top\",\"translate_pct\":2.28},\"auto_break_enabled\":false,\"max_lines_per_section\":7,\"max_words_per_line\":4},\"caption_style_template_overrides\":{\"key\":{\"template\":{\"key\":\"key\",\"label\":\"label\",\"requires_high_fps\":false},\"text_font\":\"text_font\",\"text_scale\":3.06,\"text_color\":\"text_color\",\"text_align\":\"start\",\"text_style\":\"normal\",\"text_weight\":\"normal\",\"text_transform\":\"none\",\"text_blend_mode\":\"normal\",\"text_shadow\":{\"enabled\":true,\"color\":\"color\",\"opacity\":8.16,\"blur\":9.65,\"offset_x\":6.04,\"offset_y\":9.76},\"text_outline\":{\"enabled\":true,\"color\":\"color\",\"opacity\":8.28,\"width\":5.65},\"background_enabled\":false,\"background_color\":\"background_color\",\"background_opacity\":7.33,\"background_blur\":8.59,\"background_border_radius\":1.83,\"word_highlights_enabled\":false,\"word_highlights_color\":\"word_highlights_color\",\"word_highlights_background_color\":\"word_highlights_background_color\",\"word_highlights_opacity\":4.2,\"word_highlights_border_radius\":2.37,\"word_highlights_blur\":5.39,\"section_animation\":{\"enter_type\":\"none\",\"exit_type\":\"none\"},\"word_animation\":{\"enter_type\":\"none\",\"exit_type\":\"none\"},\"character_animation\":{\"enter_type\":\"none\",\"exit_type\":\"none\"},\"cursor_enabled\":false,\"width_pct\":1.75,\"horizontal_placement\":{\"align\":\"left\",\"translate_pct\":1.2},\"vertical_placement\":{\"align\":\"top\",\"translate_pct\":2.28},\"auto_break_enabled\":false,\"max_lines_per_section\":7,\"max_words_per_line\":4}},\"public_share_id\":\"public_share_id\",\"aspect_ratio\":\"16:9\",\"agent_settings\":{\"tool_settings\":{\"key\":{\"skip_confirmation\":false}}}}}";

        var instance = TestJson.Deserialize<global::ElevenLabs.PodcastProjectResponseModel>(wire);
        var serialized = TestJson.Serialize(instance);

        JsonAssert.AreEquivalent(
            wire,
            serialized,
            "global::ElevenLabs.PodcastProjectResponseModel did not round-trip."
        );
    }
}
