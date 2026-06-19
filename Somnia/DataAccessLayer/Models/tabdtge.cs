using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Dati generali dichiarazioni
/// </summary>
[PrimaryKey("tb_coddtge", "tb_anno")]
[Table("tabdtge")]
public partial class tabdtge
{
    /// <summary>
    /// Codice elemento (procedura)
    /// </summary>
    [Key]
    public short tb_coddtge { get; set; }

    /// <summary>
    /// Anno di competenza
    /// </summary>
    [Key]
    public short tb_anno { get; set; }

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tb_desdtge { get; set; }

    /// <summary>
    /// Codice anagrafica consulente
    /// </summary>
    public int tb_anacons { get; set; }

    /// <summary>
    /// Codice indirizzo
    /// </summary>
    public int tb_coddest { get; set; }

    /// <summary>
    /// Codice Caf/Intermediario
    /// </summary>
    public short tb_codcaaf { get; set; }
}
