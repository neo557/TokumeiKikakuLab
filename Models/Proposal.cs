
using System.ComponentModel.DataAnnotations;

namespace TokumeiKikakuLab.Models;

public class Proposal
{
    public int Id { get; set; }

    [Required(ErrorMessage = "企画名を入力してください。")]
    [StringLength(100, ErrorMessage = "企画名は100文字以内で入力してください。")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "企画の概要を入力してください。")]
    [StringLength(2000, ErrorMessage = "概要は2000文字以内で入力してください。")]
    public string Summary { get; set; } = string.Empty;

    [StringLength(50)]
    public string Category { get; set; } = "その他";

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public int EndorsementCount { get; set; } = 0;

    public int CommentCount { get; set; } = 0;

    [StringLength(30)]
    public string Status { get; set; } = "アイデア段階";
}
