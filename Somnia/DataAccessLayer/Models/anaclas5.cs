using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Classificazione clienti\fornitori 5
/// </summary>
[PrimaryKey("codditt", "acl_codcla1", "acl_codcla2", "acl_codcla3", "acl_codcla4", "acl_codcla5", "acl_tipo5")]
[Table("anaclas5")]
public partial class anaclas5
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
    [StringLength(5)]
    [Unicode(false)]
    public string acl_codcla4 { get; set; } = null!;

    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string acl_codcla5 { get; set; } = null!;

    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string acl_tipo5 { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? acl_descla5 { get; set; }

    [Unicode(false)]
    public string? acl_note5 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? acl_gif5 { get; set; }
}
