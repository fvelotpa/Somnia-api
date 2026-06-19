using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "acu_codice")]
[Table("anaconfui")]
public partial class anaconfui
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice/Nome della proprietà/funzionalità
    /// </summary>
    [Key]
    [StringLength(255)]
    [Unicode(false)]
    public string acu_codice { get; set; } = null!;

    /// <summary>
    /// Valore della proprietà/funzionalità
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string acu_valore { get; set; } = null!;
}
