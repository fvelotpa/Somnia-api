using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Classificazione clienti\fornitori 2
/// </summary>
[PrimaryKey("codditt", "acl_codcla1", "acl_codcla2", "acl_tipo2")]
[Table("anaclas2")]
public partial class anaclas2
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
    [StringLength(1)]
    [Unicode(false)]
    public string acl_tipo2 { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? acl_descla2 { get; set; }

    [Unicode(false)]
    public string? acl_note2 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? acl_gif2 { get; set; }
}
