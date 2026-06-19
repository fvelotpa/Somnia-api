using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Dettaglio gestione avanzata prezzi sconti
/// </summary>
[PrimaryKey("codditt", "ga_codgaps")]
[Table("gapsmaster")]
public partial class gapsmaster
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Categoria
    /// </summary>
    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string ga_codgaps { get; set; } = null!;

    /// <summary>
    /// Descrizione categoria
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string ga_desgaps { get; set; } = null!;

    /// <summary>
    /// Tipo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ga_tipo { get; set; } = null!;

    /// <summary>
    /// Codice cliente/fornitore
    /// </summary>
    public int ga_conto { get; set; }

    /// <summary>
    /// Codice Destinazione
    /// </summary>
    public int ga_coddest { get; set; }

    /// <summary>
    /// Cod. categoria
    /// </summary>
    public short ga_categ { get; set; }

    /// <summary>
    /// Classe sconto
    /// </summary>
    public short ga_clascon { get; set; }

    /// <summary>
    /// Codice Valuta
    /// </summary>
    public short ga_codvalu { get; set; }

    /// <summary>
    /// Listino
    /// </summary>
    public short ga_listino { get; set; }

    /// <summary>
    /// Data inizio validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ga_datini { get; set; }

    /// <summary>
    /// Data scadenza
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ga_datscad { get; set; }

    /// <summary>
    /// Data ultima modifica
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ga_ultagg { get; set; }

    /// <summary>
    /// Tipo conto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ga_tipoconto { get; set; } = null!;
}
