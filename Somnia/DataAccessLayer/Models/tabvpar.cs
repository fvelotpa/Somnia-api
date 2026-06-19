using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Voci parcellazione
/// </summary>
[PrimaryKey("tb_codvpar", "codditt")]
[Table("tabvpar")]
public partial class tabvpar
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice voce parcellazione
    /// </summary>
    [Key]
    [StringLength(18)]
    [Unicode(false)]
    public string tb_codvpar { get; set; } = null!;

    /// <summary>
    /// Descrizione voce parcellazione
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string tb_desvpar { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipovoce { get; set; } = null!;

    /// <summary>
    /// Tipo riga parc. : C=compenso N=spese ant. dallo studio K=cassa comm. S=spese generali T=spese ant. dal cliente
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tiporiga { get; set; } = null!;

    /// <summary>
    /// Un. misura (validi : HR / blank / N. )
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string tb_unmis { get; set; } = null!;

    /// <summary>
    /// Codice Iva
    /// </summary>
    public short tb_pcodiva { get; set; }

    /// <summary>
    /// Codice Controp. ricavo /rimborso
    /// </summary>
    public short tb_pcontrop { get; set; }

    /// <summary>
    /// Testo
    /// </summary>
    [Unicode(false)]
    public string? tb_pnote { get; set; }

    /// <summary>
    /// Proponi  testo fatturazione nei documenti 1=si 0=no
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_pesoca { get; set; }

    /// <summary>
    /// Data ultimo aggiorn.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_ultagg { get; set; }

    /// <summary>
    /// Nome utente ultima modifica
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? tb_opnome { get; set; }

    /// <summary>
    /// Codice Controp. costo/spesa
    /// </summary>
    public short tb_contropac { get; set; }

    /// <summary>
    /// Da fatturare S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_dafatt { get; set; } = null!;

    /// <summary>
    /// Applica ritenuta S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_apprit { get; set; } = null!;

    /// <summary>
    /// Applica cassa comm. S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_appcascom { get; set; } = null!;

    /// <summary>
    /// Applica spese generali S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_appspegen { get; set; } = null!;

    /// <summary>
    /// Tipo documento F=fattura/parcella N=nota acc. A=doc. di acconto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipdoc { get; set; } = null!;

    /// <summary>
    /// Qta da proporre
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_qtadapr { get; set; }

    /// <summary>
    /// Importo da proporre
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_impdapr { get; set; }

    /// <summary>
    /// Tipo inputazione V=valore (forfait) Q=qta P=prezzo e qta X=qta e valore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipoinp { get; set; } = null!;

    /// <summary>
    /// Codice rilancio studi di settore (non gestito per ora)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? tb_rilss { get; set; }
}
