using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "md_codice")]
[Table("modellidoc")]
public partial class modellidoc
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string md_codice { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string? md_descr { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string md_tipork { get; set; } = null!;

    [StringLength(3)]
    [Unicode(false)]
    public string md_serie { get; set; } = null!;

    public short md_codtpbf { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string md_obsoleto { get; set; } = null!;

    /// <summary>
    /// Sostituisci tipo B/F con quello presente in anagrafica
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string md_sosttpbf { get; set; } = null!;
}
