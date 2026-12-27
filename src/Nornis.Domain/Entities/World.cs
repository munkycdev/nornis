using Nornis.Domain.Models;

namespace Nornis.Domain.Entities;

public class World
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string? GameSystem { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public Guid CreatedByUserId { get; set; }

    /// <summary>
    /// Per-world daily AI budget override in USD; when null the server-configured
    /// default applies.
    /// </summary>
    public decimal? DailyAiBudgetUsd { get; set; }

    /// <summary>GM-chosen URL slug for public read-only access (nornis.munkyc.dev/w/{slug}).
    /// Kept when access is toggled off, so re-enabling restores the same link.</summary>
    public string? PublicSlug { get; set; }

    /// <summary>Gate for anonymous read-only access to party-visible knowledge. Default off.</summary>
    public bool PublicAccessEnabled { get; set; }

    /// <summary>
    /// GM-configured monthly spend cap (USD) for anonymous "Ask the Loremaster" on the public
    /// site. This value is also the on/off switch: null or ≤ 0 means public Ask is disabled
    /// (the safe default). A positive value enables it, capped at that much AI spend per
    /// calendar month. Independent of <see cref="DailyAiBudgetUsd"/>, which still applies as a
    /// backstop; public Ask is allowed only when both budgets have room.
    /// </summary>
    public decimal? PublicAskMonthlyBudgetUsd { get; set; }

    /// <summary>
    /// GM-configured monthly spend cap (USD) for Prep drafting, a pool of its own: drafting
    /// never draws on <see cref="DailyAiBudgetUsd"/>, and the daily cap never blocks it.
    /// Null inherits the configured default; zero blocks drafting.
    /// </summary>
    public decimal? PrepMonthlyBudgetUsd { get; set; }

    /// <summary>
    /// Routes accept-time summary refreshes through review instead of the default trusted
    /// write. Off by default: a refreshed summary restates already-accepted knowledge, and
    /// most GMs will not want a review round per restatement — but the gate is theirs to
    /// want (see the 2026-08-05 amendment in ai-extraction.md).
    /// </summary>
    public bool SummaryReviewRequired { get; set; }

    /// <summary>
    /// How many questions a check-in asks on Home (feature 44), 1 to 10. The rest of what the
    /// evidence produced waits on the Check-in page. Per world because Dave asked for it to be
    /// configurable; the cadence stays a server option beside the continuity thresholds.
    /// </summary>
    public int CheckInQuestionCount { get; set; } = DefaultCheckInQuestionCount;

    public const int DefaultCheckInQuestionCount = 5;

    /// <summary>The most a world may ask per check-in; the setting is held to this.</summary>
    public const int MaxCheckInQuestionCount = 10;

    /// <summary>
    /// The campaign this world is playing now — what a capture belongs to unless the GM says
    /// otherwise. A fact about the table rather than a per-user preference, which is why it
    /// lives here beside the world's other settings: a player filing session notes should file
    /// them into the same run of play the GM is running.
    ///
    /// Null means no campaign is current: a world with no campaigns yet, one whose current
    /// campaign stopped being Active, or a GM who cleared it. It never means "unknown" — the
    /// capture form reads null as "no campaign" and does not guess, because a wrong campaign
    /// on a source is worse than none. Deleting the named campaign, or moving it out of
    /// Active, collapses into the same null; <see cref="Nornis.Domain.Enums.CampaignStatus"/>
    /// and this pointer are kept honest by CampaignService, the only writer.
    /// </summary>
    public Guid? CurrentCampaignId { get; set; }

    /// <summary>
    /// True for worlds instantiated from the demo template. Demo worlds are excluded from
    /// usage metrics and can be cut off from public access wholesale via the
    /// DemoWorlds:PublicAccessEnabled kill switch.
    /// </summary>
    public bool IsDemo { get; set; }

    /// <summary>
    /// Whether this demo world was created with the guided tutorial. Only meaningful when
    /// <see cref="IsDemo"/> is true; the tutorial UI (feature 20 phase C) keys off it.
    /// </summary>
    public bool TutorialEnabled { get; set; }

    /// <summary>
    /// True for a hand-authored master world that exists to be exported as a template
    /// package. Purely a UI grouping hint — the world switcher files these under a
    /// "Templates" section so they stay reachable without cluttering the everyday list.
    /// The opposite of <see cref="IsDemo"/>, which marks a world instantiated *from* a
    /// template; nothing in the demo clone path reads this flag.
    /// </summary>
    public bool IsTemplate { get; set; }

    /// <summary>
    /// When a host last claimed the right to run this world's automatic continuity assessment.
    /// The auto-trigger is a background loop in the API, so any moment two API replicas exist —
    /// steadily, or briefly while a rolling deploy overlaps revisions — both can find the same
    /// world eligible and both spend a paid AI call on it. Claiming is a conditional write:
    /// exactly one host wins, and the loser skips.
    ///
    /// Null means never claimed. A claim older than the configured timeout is treated as
    /// abandoned so a host that crashed mid-assessment does not park the world forever.
    /// </summary>
    public DateTimeOffset? ContinuityAuditClaimedAt { get; set; }

    /// <summary>The world's key art (feature 42); null when it has none.</summary>
    public WorldKeyArt? KeyArt { get; set; }

    /// <summary>The GM's working brief for generating key art, kept so a reload doesn't lose it.</summary>
    public string? KeyArtBrief { get; set; }

    /// <summary>
    /// The latest generation's options, at most one generation's worth: generating again deletes
    /// the ones not chosen, so a world holds the chosen art and these, nothing more.
    /// </summary>
    public List<Guid> KeyArtOptionIds { get; set; } = [];

    /// <summary>
    /// The calendar month (yyyy-MM, UTC) <see cref="KeyArtImagesGenerated"/> counts. Null means no
    /// key art has been generated yet; a new month starts the count again.
    /// </summary>
    public string? KeyArtImagesMonth { get; set; }

    /// <summary>Key-art images generated in <see cref="KeyArtImagesMonth"/>, counted before each call.</summary>
    public int KeyArtImagesGenerated { get; set; }

    public byte[] RowVersion { get; set; } = [];

    // Navigation properties
    public User CreatedByUser { get; set; } = null!;

    public ICollection<WorldMember> WorldMembers { get; set; } = [];

    public ICollection<Campaign> Campaigns { get; set; } = [];

    public Campaign? CurrentCampaign { get; set; }
}
