using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Modalità di creaz. lotto alfanum
/// </summary>
[PrimaryKey("tb_codlotx", "codditt")]
[Table("tablotx")]
public partial class tablotx
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. modalità di creazione lotto alfanum
    /// </summary>
    [Key]
    public short tb_codlotx { get; set; }

    /// <summary>
    /// Descrizione  modalità di creazione lotto alfanum
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_deslotx { get; set; }

    /// <summary>
    /// Giorni da aggiungere alla data documento per calcolare in automatico la data di scadenza lotto
    /// </summary>
    public short tb_ggscad { get; set; }

    /// <summary>
    /// Tipo creazione prima parte cod. lotto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipocod1 { get; set; } = null!;

    /// <summary>
    /// Tipo creazione seconda parte cod. lotto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipocod2 { get; set; } = null!;

    /// <summary>
    /// Tipo creazione terza parte cod. lotto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipocod3 { get; set; } = null!;

    /// <summary>
    /// Tipo creazione quarta parte cod. lotto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipocod4 { get; set; } = null!;

    /// <summary>
    /// Testo fisso (utilizzato con tb_tipocod = &apos;X&apos;)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? tb_testofisso { get; set; }

    /// <summary>
    /// lunghezza che dovrà occupare il campo tb_tipocod1 nel codice lotto alfanumerico
    /// </summary>
    public short tb_lencod1 { get; set; }

    /// <summary>
    /// lunghezza che dovrà occupare il campo tb_tipocod2 nel codice lotto alfanumerico
    /// </summary>
    public short tb_lencod2 { get; set; }

    /// <summary>
    /// lunghezza che dovrà occupare il campo tb_tipocod3 nel codice lotto alfanumerico
    /// </summary>
    public short tb_lencod3 { get; set; }

    /// <summary>
    /// lunghezza che dovrà occupare il campo tb_tipocod4 nel codice lotto alfanumerico
    /// </summary>
    public short tb_lencod4 { get; set; }
}
