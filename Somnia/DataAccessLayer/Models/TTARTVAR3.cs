using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "arv_codvar", "codditt")]
[Table("TTARTVAR3")]
public partial class TTARTVAR3
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Codice ident. Variante
    /// </summary>
    [Key]
    [StringLength(8)]
    [Unicode(false)]
    public string arv_codvar { get; set; } = null!;

    /// <summary>
    /// Descrizione variante
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? arv_descr { get; set; }
}
