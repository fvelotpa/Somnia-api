using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "in_codice")]
[Table("causeindisp")]
public partial class causeindisp
{
    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice causale indisponibilità
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string in_codice { get; set; } = null!;

    /// <summary>
    /// Descrizione causale indisponibilità
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string in_causa { get; set; } = null!;
}
