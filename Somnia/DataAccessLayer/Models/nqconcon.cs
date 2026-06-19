using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("qcc_numcontr", "qcc_rev", "codditt")]
[Table("nqconcon")]
public partial class nqconcon
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// numero contratto
    /// </summary>
    [Key]
    public int qcc_numcontr { get; set; }

    /// <summary>
    /// revisione /id rinnovo (es. 1) (o 1,2)
    /// </summary>
    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal qcc_rev { get; set; }

    /// <summary>
    /// data di contrattualizz. della  revisione corrente
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime qcc_datarev { get; set; }

    /// <summary>
    /// canone base  BCA del periodo  in corso (tempo effettivo di validità del rinnovo)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal qcc_canoneac { get; set; }

    /// <summary>
    /// importo canone in corso relativo all&apos;anno cioè a 12 mesi
    /// </summary>
    [Column(TypeName = "money")]
    public decimal qcc_canonean { get; set; }

    /// <summary>
    /// canone per.  in corso , descrizione / composizione (note, es cosa comprende, info non strutturate)
    /// </summary>
    [Unicode(false)]
    public string? qcc_canoneacx { get; set; }

    /// <summary>
    /// data decorrenza attuale del canone (datini) inizio validità (es. 1/10/2011, opp 1/1/2012)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? qcc_datadec { get; set; }

    /// <summary>
    /// data scadenza ( attuale del canone) (datfin) fine validità (31/12/2011, 31/12/2012)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? qcc_datascad { get; set; }

    /// <summary>
    /// Periodo fatt. canone (rateizzaz. fattura). :  mese, bimestre, trimestre, quadrim(R) , semestre (U), anno, P=personalizzato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qcc_periodfc { get; set; } = null!;

    /// <summary>
    /// cod. agente
    /// </summary>
    public short qcc_codcage { get; set; }

    /// <summary>
    /// Perc. provvigioni
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal qcc_provv { get; set; }

    /// <summary>
    /// Importo Provv. 1.o agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal qcc_vprovv { get; set; }

    /// <summary>
    /// Stato periodo C=in corso, Z=chiuso A= futuro NON GESTITO
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qcc_statusp { get; set; } = null!;

    /// <summary>
    /// fatturato il canone  per il periodo in corso S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qcc_fatturato { get; set; } = null!;

    /// <summary>
    /// Descriz. in fattura canone
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? qcc_descanf { get; set; }

    /// <summary>
    /// cod. pagamento canone (in base alla fatturazione, cioè è il paamento di una rata, di una fattura ) canone base
    /// </summary>
    public short qcc_codpaga { get; set; }

    /// <summary>
    /// data fatturato fino al ...
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? qcc_dtfcultf { get; set; }

    /// <summary>
    /// canone  del periodo  in corso giàfatturato
    /// </summary>
    [Column(TypeName = "money")]
    public decimal qcc_canonefat { get; set; }

    /// <summary>
    /// data ultima operazione di modifica/inserimento (agg in automatico al salvataggio)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime qcc_ultagg { get; set; }

    /// <summary>
    /// nome operatore ultimo
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string qcc_opnome { get; set; } = null!;

    /// <summary>
    /// cod. pagamento pacchetti-licenze (per operaz in corso d&apos;anno, agg utenti,agg moduli..)
    /// </summary>
    public short qcc_codpapa { get; set; }

    /// <summary>
    /// cod. pagamento canoni variabili (i canoni variabili sulla base del parco, al 31/12)
    /// </summary>
    public short qcc_codpacv { get; set; }

    /// <summary>
    /// Periodo fatt. canoni variabili [riferito a qcc_codpacv]  (rateizzaz. fattura). :  mese, bimestre, trimestre, quadrim(R) , semestre (U), anno, P=personalizzato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qcc_periodfcv { get; set; } = null!;

    /// <summary>
    /// Importo canoni variabil da fatturare
    /// </summary>
    [Column(TypeName = "money")]
    public decimal qcc_impcvdf { get; set; }

    /// <summary>
    /// data fino alla quale ho fatturato canoni varibili
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime qcc_datacv { get; set; }

    /// <summary>
    /// Importo canoni variabil già fatturato
    /// </summary>
    [Column(TypeName = "money")]
    public decimal qcc_impcvgf { get; set; }

    /// <summary>
    /// Importo Kit manuali + CD su parco (prima era nnc_giafatac) [kit attivazione]
    /// </summary>
    [Column(TypeName = "money")]
    public decimal qcc_impkitatt { get; set; }

    /// <summary>
    /// Importo Kit manuali + CD (prima era nncc_impcan)  [kit attivazione nuovi clienti]
    /// </summary>
    [Column(TypeName = "money")]
    public decimal qcc_impkitattnc { get; set; }

    /// <summary>
    /// check Kit manuali + CD sul parco (prima era nnc_commeca) ) = check per kit attivaz parco
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qcc_kitattp { get; set; } = null!;

    /// <summary>
    /// check Kit manuali + CD  (prima era nnc_perccan) ) = check per kit attivaz
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qcc_kitatt { get; set; } = null!;

    /// <summary>
    /// Ha busrila?
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qcc_busrila { get; set; } = null!;
}
