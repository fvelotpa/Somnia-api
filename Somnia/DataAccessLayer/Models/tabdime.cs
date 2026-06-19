using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Elenco campi dimensioni
/// </summary>
[Table("tabdime")]
public partial class tabdime
{
    /// <summary>
    /// n. progr. di campo (cioè della dim
    /// </summary>
    [Key]
    public int tb_coddimd { get; set; }

    /// <summary>
    /// Descrizione del campo (della dimensione)
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? tb_desdimd { get; set; }

    /// <summary>
    /// scenario
    /// </summary>
    public short tb_scenario { get; set; }

    /// <summary>
    /// gruppo nella selezione delle dimensioni (1=cliente/fornitore, 2=prodotto 3= periodo 4=documento , per ora)
    /// </summary>
    public short tb_gruppo { get; set; }

    /// <summary>
    /// flag se presente il combo codice/descr/cod+descr/descr+cod nella selezione del campo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_flcombo { get; set; } = null!;

    /// <summary>
    /// nome tabella.campo da prelevare nella query dinamica (cod. o campo unico)
    /// </summary>
    [StringLength(120)]
    [Unicode(false)]
    public string? tb_fieldname { get; set; }

    /// <summary>
    /// nome tabella.campo da prelevare nella query dinamica (descriizone)
    /// </summary>
    [StringLength(120)]
    [Unicode(false)]
    public string? tb_fieldnamd { get; set; }

    /// <summary>
    /// alias per query e int. colonne
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_alias { get; set; }

    /// <summary>
    /// Tipo campo S=Stringa N=Numero D=Data Q=Quantità P=Prezzo I=Importo V=Prezzo in vauta L=Importo in valuta
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipo { get; set; } = null!;

    /// <summary>
    /// ordine nella griglia dei dettagli (non gestito per ora)
    /// </summary>
    public short tb_orderdet { get; set; }

    /// <summary>
    /// Visulaizza nelle dimensioni (per ora non gest)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_visdim { get; set; } = null!;

    /// <summary>
    /// Visulaizza nella griglia dettaglio(campo preesistente DA GESTIRE IN verisone 16 ( NET 2011 ))
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_visdet { get; set; } = null!;

    /// <summary>
    /// Numero decimali da mostrare in pivot, quando tb_tipo vale N o Q
    /// </summary>
    public short tb_ndec { get; set; }

    /// <summary>
    /// Decodifiche dei campi tipo (ad esempio A;Fattura immediata;B;DDT emesso;...)
    /// </summary>
    [Unicode(false)]
    public string? tb_valtipo { get; set; }
}
