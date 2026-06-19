using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Classificazione clienti\fornitori 3
/// </summary>
[PrimaryKey("codditt", "acl_codcla1", "acl_codcla2", "acl_codcla3", "acl_tipo3")]
[Table("anaclas3")]
public partial class anaclas3
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string acl_codcla1 { get; set; } = null!;

    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string acl_codcla2 { get; set; } = null!;

    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string acl_codcla3 { get; set; } = null!;

    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string acl_tipo3 { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? acl_descla3 { get; set; }

    [Unicode(false)]
    public string? acl_note3 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? acl_gif3 { get; set; }
}
