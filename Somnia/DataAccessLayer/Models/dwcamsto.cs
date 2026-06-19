using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Impostazione analisi, campi aggiungivi calcolati  (DWH)
/// </summary>
[PrimaryKey("cc_coddwim", "cc_progr", "cc_dataora", "codditt")]
[Table("dwcamsto")]
public partial class dwcamsto
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod. analisi
    /// </summary>
    [Key]
    public short cc_coddwim { get; set; }

    /// <summary>
    /// progressivo (dal counter del temporaneo, riscritto ogni volta)
    /// </summary>
    [Key]
    public int cc_progr { get; set; }

    /// <summary>
    /// nome tabella.campo 1. elem.
    /// </summary>
    [StringLength(120)]
    [Unicode(false)]
    public string? cc_fieldname1 { get; set; }

    /// <summary>
    /// nome tabella.campo 2. elem.
    /// </summary>
    [StringLength(120)]
    [Unicode(false)]
    public string? cc_fieldname2 { get; set; }

    /// <summary>
    /// tipo operazione algebrica +-*/
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cc_tipoop { get; set; } = null!;

    /// <summary>
    /// tipo : N = calcolo tra valori assoluti (valore) S=percentuale  T=trend perc. V=trend valore ( M=media non usato) R=perc di riga C=perc di colonna
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cc_perc { get; set; } = null!;

    /// <summary>
    /// calcolato sui subtotali S/N (N=su riga)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cc_suisubt { get; set; } = null!;

    /// <summary>
    /// alias del campo di tabdimd (1.o elem)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? cc_alias1 { get; set; }

    /// <summary>
    /// alias del campo (2.o elem)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? cc_alias2 { get; set; }

    /// <summary>
    /// alias del campo risultato (intest. colonna query/griglia)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? cc_alias { get; set; }

    /// <summary>
    /// formula
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? cc_formula { get; set; }

    /// <summary>
    /// data ora (comrpeso i secondi) della memorizzazione
    /// </summary>
    [Key]
    [Column(TypeName = "datetime")]
    public DateTime cc_dataora { get; set; }

    /// <summary>
    /// Tipo campo risultante N=numero (default) S=stringa D=data
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cc_tipo { get; set; } = null!;

    /// <summary>
    /// Numero decimali da mostrare in pivot per il campo calcolato, quando cc_tipo vale N
    /// </summary>
    public short cc_ndec { get; set; }
}
