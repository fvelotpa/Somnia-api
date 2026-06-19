using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Modalità di creaz. codice articolo
/// </summary>
[PrimaryKey("codditt", "tb_codtpcr")]
[Table("tabtpcr")]
public partial class tabtpcr
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. modalità di creazione articolo
    /// </summary>
    [Key]
    public short tb_codtpcr { get; set; }

    /// <summary>
    /// Descrizione  modalità di creazione articolo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_destpcr { get; set; }

    /// <summary>
    /// Tipo creazione prima parte cod. articolo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipocod1 { get; set; } = null!;

    /// <summary>
    /// Tipo creazione seconda parte cod. articolo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipocod2 { get; set; } = null!;

    /// <summary>
    /// Tipo creazione terza parte cod. articolo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipocod3 { get; set; } = null!;

    /// <summary>
    /// Lunghezza che dovrà occupare il campo tb_tipocod1 nel codice articolo
    /// </summary>
    public short tb_lencod1 { get; set; }

    /// <summary>
    /// Lunghezza che dovrà occupare il campo tb_tipocod2 nel codice articolo
    /// </summary>
    public short tb_lencod2 { get; set; }

    /// <summary>
    /// Lunghezza che dovrà occupare il campo tb_tipocod3 nel codice articolo
    /// </summary>
    public short tb_lencod3 { get; set; }

    /// <summary>
    /// Testo fisso prima parte codice articolo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_testofisso1 { get; set; }

    /// <summary>
    /// Testo fisso seconda parte codice articolo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_testofisso2 { get; set; }

    /// <summary>
    /// Testo fisso terza parte codice articolo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_testofisso3 { get; set; }
}
