using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Legami tra i campi di anagrafiche e i campi di documenti
/// </summary>
[PrimaryKey("codditt", "tb_codlean", "tb_riga")]
[Table("tablean")]
public partial class tablean
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice legame
    /// </summary>
    [Key]
    public int tb_codlean { get; set; }

    /// <summary>
    /// Numero riga per legame
    /// </summary>
    [Key]
    public int tb_riga { get; set; }

    /// <summary>
    /// Tipo gestione - Offerte/Ordini/Doc. di magazzino
    /// </summary>
    public short tb_tipogest { get; set; }

    /// <summary>
    /// Tipo documento, se NULL - tutti i documenti per Nome tabella doc.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipork { get; set; } = null!;

    /// <summary>
    /// Nome tabella documento
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string tb_nometab { get; set; } = null!;

    public short tb_istestata { get; set; }

    /// <summary>
    /// Serie doc., se NULL - tutte le serie
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? tb_serie { get; set; }

    /// <summary>
    /// Tipo B/F doc., se 0 - tutti Tipi B/F
    /// </summary>
    public int tb_tipobf { get; set; }

    /// <summary>
    /// Cod. conto conto, se 0 - tutti i conti
    /// </summary>
    public int tb_conto { get; set; }

    /// <summary>
    /// Nome campo doc.
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_nomecampodoc { get; set; } = null!;

    /// <summary>
    /// Nome tabella anagrafica
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string tb_nometaban { get; set; } = null!;

    /// <summary>
    /// Campo tabella anagrafica
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string tb_nomecampoan { get; set; } = null!;
}
