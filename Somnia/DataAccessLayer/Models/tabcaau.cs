using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Casse automatiche (GPV)
/// </summary>
[PrimaryKey("codditt", "tb_codcaau")]
[Table("tabcaau")]
public partial class tabcaau
{
    /// <summary>
    /// Codice ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice cassa automatica
    /// </summary>
    [Key]
    public short tb_codcaau { get; set; }

    /// <summary>
    /// Descrizione cassa automatica
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_descaau { get; set; }

    /// <summary>
    /// Percorso scambio dati
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string tb_cartella { get; set; } = null!;

    /// <summary>
    /// Abilita crittografia file
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_flabcrittfile { get; set; } = null!;

    /// <summary>
    /// Tipo cassa
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipocassa { get; set; } = null!;
}
