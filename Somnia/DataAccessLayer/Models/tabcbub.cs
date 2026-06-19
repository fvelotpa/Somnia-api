using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "tb_codcbub")]
[Table("tabcbub")]
public partial class tabcbub
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice batch
    /// </summary>
    [Key]
    public int tb_codcbub { get; set; }

    /// <summary>
    /// Descrizione batch
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string tb_descbub { get; set; } = null!;

    /// <summary>
    /// Nome operatore
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string tb_opnome { get; set; } = null!;

    /// <summary>
    /// Nome programma
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_programma { get; set; } = null!;

    /// <summary>
    /// Descrizione programma
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string tb_desprogr { get; set; } = null!;

    /// <summary>
    /// Profilo di Business
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_profilo { get; set; } = null!;

    /// <summary>
    /// Configurazione del programma
    /// </summary>
    [Unicode(false)]
    public string? tb_filebub { get; set; }
}
